using System.Text.RegularExpressions;
using GestionPressing.Data;
using GestionPressing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionPressing.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("admin/[action]/{id?}")]
    public class AdminController : Controller
    {
        private readonly PressingDbContext _context;

        public static readonly string[] EtapesWorkflow =
        {
            "En attente",
            "En lavage",
            "Repassage",
            "Prêt",
            "Livré"
        };

        public AdminController(PressingDbContext context)
        {
            _context = context;
        }

        // ==================== 1. DASHBOARD ANALYTIQUE (LINQ) ====================

        [HttpGet("/admin")]
        public IActionResult Dashboard()
        {
            var commandesQuery = _context.Commandes.AsQueryable();

            var countsByStatut = commandesQuery
                .GroupBy(c => c.Statut)
                .Select(g => new { Statut = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Statut, x => x.Count);

            var repartitionComplete = EtapesWorkflow.ToDictionary(
                etape => etape,
                etape => countsByStatut.ContainsKey(etape) ? countsByStatut[etape] : 0
            );

            var topArticles = _context.LignesCommande
                .Include(l => l.ArticleService)
                .Where(l => l.ArticleService != null)
                .GroupBy(l => new
                {
                    l.ArticleServiceId,
                    l.ArticleService!.NomArticle,
                    l.ArticleService.TypePrestation
                })
                .Select(g => new TopArticleStat
                {
                    NomArticle = g.Key.NomArticle,
                    TypePrestation = g.Key.TypePrestation,
                    QuantiteTotale = g.Sum(x => x.Quantite),
                    ChiffreAffaires = g.Sum(x => (decimal?)x.SousTotal) ?? 0m
                })
                .OrderByDescending(x => x.QuantiteTotale)
                .Take(5)
                .ToList();

            var vm = new AdminDashboardViewModel
            {
                ChiffreAffairesEncaisse = commandesQuery
                    .Where(c => c.EstPaye)
                    .Sum(c => (decimal?)c.Total) ?? 0m,

                MontantEnAttentePaiement = commandesQuery
                    .Where(c => !c.EstPaye)
                    .Sum(c => (decimal?)c.Total) ?? 0m,

                TotalCommandes = commandesQuery.Count(),

                CommandesEnCoursAtelier = commandesQuery
                    .Count(c => c.Statut == "En attente" || c.Statut == "En lavage" || c.Statut == "Repassage"),

                CommandesPretes = commandesQuery.Count(c => c.Statut == "Prêt"),

                TotalClients = _context.Clients.Count(),

                RepartitionStatuts = repartitionComplete,
                TopArticles = topArticles,

                DernieresCommandes = _context.Commandes
                    .Include(c => c.Client)
                    .Include(c => c.LignesCommande)
                    .OrderByDescending(c => c.DateCommande)
                    .Take(6)
                    .ToList()
            };

            return View(vm);
        }

        // ==================== 2. GESTION DES COMMANDES & WORKFLOW ====================

        [HttpGet]
        public IActionResult Commandes(string? statut, string? paiement, string? search)
        {
            ViewBag.EtapesWorkflow = EtapesWorkflow;
            ViewBag.SelectedStatut = statut;
            ViewBag.SelectedPaiement = paiement;
            ViewBag.SearchQuery = search;

            var query = _context.Commandes
                .Include(c => c.Client)
                .Include(c => c.LignesCommande!)
                    .ThenInclude(l => l.ArticleService)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(statut))
            {
                query = query.Where(c => c.Statut == statut);
            }

            if (paiement == "paye")
            {
                query = query.Where(c => c.EstPaye);
            }
            else if (paiement == "nonpaye")
            {
                query = query.Where(c => !c.EstPaye);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLower();
                query = query.Where(c =>
                    c.CodeTicket.ToLower().Contains(term) ||
                    (c.Client != null && (
                        c.Client.Nom.ToLower().Contains(term) ||
                        c.Client.Prenom.ToLower().Contains(term) ||
                        c.Client.Telephone.Contains(term)
                    )));
            }

            var commandes = query
                .OrderByDescending(c => c.DateCommande)
                .ToList();

            return View(commandes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangerStatut(int id, string nouveauStatut, string? returnTo = "Commandes")
        {
            if (!EtapesWorkflow.Contains(nouveauStatut))
            {
                TempData["ErrorAlert"] = "Statut de workflow invalide.";
                return RedirectToAction("Commandes");
            }

            var commande = _context.Commandes.Find(id);
            if (commande == null)
            {
                TempData["ErrorAlert"] = $"La commande #{id} est introuvable.";
                return RedirectToAction("Commandes");
            }

            commande.Statut = nouveauStatut;
            _context.SaveChanges();

            TempData["SuccessAlert"] = $"Ticket {commande.CodeTicket} passé à l'étape « {nouveauStatut} ».";

            if (returnTo == "Details")
                return RedirectToAction("Details", new { id });

            return RedirectToAction("Commandes");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TogglePaiement(int id, string? returnTo = "Commandes")
        {
            var commande = _context.Commandes.Find(id);
            if (commande == null)
            {
                TempData["ErrorAlert"] = $"La commande #{id} est introuvable.";
                return RedirectToAction("Commandes");
            }

            commande.EstPaye = !commande.EstPaye;
            _context.SaveChanges();

            TempData["SuccessAlert"] = commande.EstPaye
                ? $"Paiement confirmé pour le ticket {commande.CodeTicket} ({commande.Total:0.00} DH)."
                : $"Ticket {commande.CodeTicket} marqué comme non payé.";

            if (returnTo == "Details")
                return RedirectToAction("Details", new { id });

            return RedirectToAction("Commandes");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var commande = _context.Commandes
                .Include(c => c.Client)
                .Include(c => c.LignesCommande!)
                    .ThenInclude(l => l.ArticleService)
                .FirstOrDefault(c => c.Id == id);

            if (commande == null)
            {
                TempData["ErrorAlert"] = $"Le ticket #{id} est introuvable.";
                return RedirectToAction("Commandes");
            }

            ViewBag.EtapesWorkflow = EtapesWorkflow;
            return View(commande);
        }

        // ==================== 3. COMMANDE COMPTOIR (SUR PLACE) ====================

        [HttpGet]
        public IActionResult CommandeComptoir()
        {
            var vm = new CommandeComptoirViewModel
            {
                DateRetraitPrevue = DateTime.Today.AddDays(2),
                Lignes = ChargerLignesArticles(null)
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CommandeComptoir(CommandeComptoirViewModel model)
        {
            var lignesSelectionnees = model.Lignes
                .Where(l => l.Quantite > 0)
                .ToList();

            if (!lignesSelectionnees.Any())
            {
                ModelState.AddModelError("", "Veuillez sélectionner au moins un article avec une quantité supérieure à 0.");
            }

            // Validation stricte du numéro (10 chiffres exactement, sans +212)
            string telClean = (model.Telephone ?? string.Empty).Trim();
            if (!Regex.IsMatch(telClean, @"^0\d{9}$"))
            {
                ModelState.AddModelError(nameof(model.Telephone), "Le numéro de téléphone doit contenir exactement 10 chiffres sans +212 (ex: 0657890076).");
            }

            // Validation de la date de retrait (>= aujourd'hui)
            if (model.DateRetraitPrevue.Date < DateTime.Today)
            {
                ModelState.AddModelError(nameof(model.DateRetraitPrevue), "La date de retrait ne peut pas être antérieure à aujourd'hui.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var client = await _context.Clients.FirstOrDefaultAsync(c => c.Telephone == telClean);
                    if (client == null)
                    {
                        client = new Client
                        {
                            Nom = model.Nom.Trim(),
                            Prenom = model.Prenom.Trim(),
                            Telephone = telClean,
                            Adresse = model.Adresse?.Trim()
                        };
                        _context.Clients.Add(client);
                        await _context.SaveChangesAsync();
                    }
                    else if (!string.IsNullOrWhiteSpace(model.Adresse))
                    {
                        client.Adresse = model.Adresse.Trim();
                    }

                    string codeTicket = await GenererCodeTicketAsync();

                    var articlesDb = await _context.ArticleServices
                        .Where(a => lignesSelectionnees.Select(l => l.ArticleServiceId).Contains(a.Id))
                        .ToDictionaryAsync(a => a.Id);

                    var nouvellesLignes = new List<LigneCommande>();
                    foreach (var item in lignesSelectionnees)
                    {
                        if (articlesDb.TryGetValue(item.ArticleServiceId, out var art))
                        {
                            nouvellesLignes.Add(new LigneCommande
                            {
                                ArticleServiceId = art.Id,
                                Quantite = item.Quantite,
                                PrixUnitaireApplique = art.PrixUnitaire,
                                SousTotal = art.PrixUnitaire * item.Quantite
                            });
                        }
                    }

                    // Application de la remise fidélité (-10% dès 100 DH)
                    decimal sousTotal = nouvellesLignes.Sum(l => l.SousTotal);
                    decimal remise = PanierViewModel.CalculerRemise(sousTotal);
                    decimal totalNet = sousTotal - remise;

                    var commande = new Commande
                    {
                        CodeTicket = codeTicket,
                        DateCommande = DateTime.Now,
                        DateRetraitPrevue = model.DateRetraitPrevue,
                        ModeRetrait = model.ModeRetrait,
                        Statut = "En attente",
                        EstPaye = model.EstPaye,
                        ClientId = client.Id,
                        Total = totalNet,
                        LignesCommande = nouvellesLignes
                    };

                    _context.Commandes.Add(commande);
                    await _context.SaveChangesAsync();

                    TempData["SuccessAlert"] = remise > 0
                        ? $"Commande comptoir {commande.CodeTicket} enregistrée ({commande.Total:0.00} DH après remise de −{remise:0.00} DH)."
                        : $"Commande comptoir {commande.CodeTicket} enregistrée avec succès ({commande.Total:0.00} DH).";

                    return RedirectToAction("Details", new { id = commande.Id });
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Erreur lors de l'enregistrement de la commande en base de données.");
                }
            }

            var quantitesSaisies = model.Lignes.ToDictionary(l => l.ArticleServiceId, l => l.Quantite);
            model.Lignes = ChargerLignesArticles(quantitesSaisies);

            return View(model);
        }

        private List<ComptoirLigneInput> ChargerLignesArticles(Dictionary<int, int>? quantitesExistantes)
        {
            return _context.ArticleServices
                .Include(a => a.Categorie)
                .OrderBy(a => a.Categorie!.NomCategorie)
                .ThenBy(a => a.NomArticle)
                .Select(a => new ComptoirLigneInput
                {
                    ArticleServiceId = a.Id,
                    NomArticle = a.NomArticle,
                    TypePrestation = a.TypePrestation,
                    CategorieNom = a.Categorie != null ? a.Categorie.NomCategorie : "Général",
                    PrixUnitaire = a.PrixUnitaire,
                    Quantite = quantitesExistantes != null && quantitesExistantes.ContainsKey(a.Id)
                        ? quantitesExistantes[a.Id]
                        : 0
                })
                .ToList();
        }

        private async Task<string> GenererCodeTicketAsync()
        {
            string codeTicket;
            do
            {
                var suffixe = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
                codeTicket = $"PRS-{DateTime.Now.Year}-{suffixe}";
            }
            while (await _context.Commandes.AnyAsync(c => c.CodeTicket == codeTicket));

            return codeTicket;
        }
    }
}
