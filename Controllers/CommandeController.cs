using GestionPressing.Data;
using GestionPressing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionPressing.Controllers
{
    public class CommandeController : Controller
    {
        private readonly PressingDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommandeController(
            PressingDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var panier = PanierController.LirePanier(HttpContext);
            if (panier.Count == 0)
            {
                return RedirectToAction("Index", "Panier");
            }

            var model = new CheckoutViewModel();
            if (User.Identity?.IsAuthenticated == true)
            {
                var utilisateur = await _userManager.GetUserAsync(User);
                if (utilisateur == null)
                {
                    return Challenge();
                }

                RemplirInfosCompte(model, utilisateur, conserverSaisieFormulaire: false);
            }

            await RemplirResumeAsync(model, panier);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var panier = PanierController.LirePanier(HttpContext);
            if (panier.Count == 0)
            {
                return RedirectToAction("Index", "Panier");
            }

            var utiliseCompte = User.Identity?.IsAuthenticated == true;
            ApplicationUser? utilisateur = null;
            if (utiliseCompte)
            {
                utilisateur = await _userManager.GetUserAsync(User);
                if (utilisateur == null)
                {
                    return Challenge();
                }

                RemplirInfosCompte(model, utilisateur, conserverSaisieFormulaire: true);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(model.Nom))
                {
                    ModelState.AddModelError(nameof(model.Nom), "Le nom est obligatoire.");
                }
                else
                {
                    model.Nom = model.Nom.Trim();
                }

                if (string.IsNullOrWhiteSpace(model.Prenom))
                {
                    ModelState.AddModelError(nameof(model.Prenom), "Le prénom est obligatoire.");
                }
                else
                {
                    model.Prenom = model.Prenom.Trim();
                }
            }

            // Téléphone obligatoire pour tous (ticket / contact)
            if (string.IsNullOrWhiteSpace(model.Telephone) || model.Telephone.Trim() == "Non renseigné")
            {
                ModelState.AddModelError(nameof(model.Telephone), "Le numéro de téléphone est obligatoire.");
            }

            string telNettoye = (model.Telephone ?? string.Empty).Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(telNettoye, @"^0\d{9}$"))
            {
                ModelState.AddModelError(nameof(model.Telephone), "Le numéro doit contenir exactement 10 chiffres sans +212 (ex: 0657890076).");
            }

            if (model.ModeRetrait is not ("Magasin" or "Livraison"))
            {
                ModelState.AddModelError(nameof(model.ModeRetrait), "Choisissez un mode de retrait valide.");
            }

            // Adresse obligatoire et non vide (ni espaces) si Livraison
            // Adresse obligatoire et valide (au moins 3 lettres/chiffres) si Livraison
            if (string.Equals(model.ModeRetrait, "Livraison", StringComparison.OrdinalIgnoreCase))
            {
                string adrClean = (model.Adresse ?? string.Empty).Trim().Trim('"', '\'');
                if (adrClean.Count(char.IsLetterOrDigit) < 3)
                {
                    ModelState.AddModelError(nameof(model.Adresse), "Veuillez saisir une adresse de livraison valide (au moins 3 caractères alphanumériques).");
                }
                else
                {
                    model.Adresse = adrClean;
                }
            }
            else
            {
                string adrClean = (model.Adresse ?? string.Empty).Trim().Trim('"', '\'');
                model.Adresse = adrClean.Count(char.IsLetterOrDigit) < 3 ? null : adrClean;
            }
            // Date de retrait >= Aujourd'hui
            if (!model.DateRetraitPrevue.HasValue)
            {
                ModelState.AddModelError(nameof(model.DateRetraitPrevue), "La date de retrait prévue est obligatoire.");
            }
            else if (model.DateRetraitPrevue.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError(nameof(model.DateRetraitPrevue), "La date de retrait ne peut pas être antérieure à aujourd'hui.");
            }

            var articles = panier.Count == 0
                ? new List<ArticleService>()
                : await _context.ArticleServices
                    .AsNoTracking()
                    .Where(article => panier.Keys.Contains(article.Id))
                    .ToListAsync();

            if (articles.Count != panier.Count)
            {
                ModelState.AddModelError(string.Empty, "Un article du panier n'est plus disponible. Vérifiez le panier avant de continuer.");
            }

            if (!ModelState.IsValid)
            {
                await RemplirResumeAsync(model, panier, articles);
                return View(model);
            }

            // Mettre à jour le profil ApplicationUser si téléphone/adresse ont été renseignés
            if (utiliseCompte && utilisateur != null)
            {
                bool profilModifie = false;
                string telSaisi = model.Telephone!.Trim();
                string? adrSaisie = string.IsNullOrWhiteSpace(model.Adresse) ? null : model.Adresse.Trim();

                if (utilisateur.PhoneNumber != telSaisi)
                {
                    utilisateur.PhoneNumber = telSaisi;
                    profilModifie = true;
                }
                if (adrSaisie != null && utilisateur.Adresse != adrSaisie)
                {
                    utilisateur.Adresse = adrSaisie;
                    profilModifie = true;
                }
                if (profilModifie)
                {
                    await _userManager.UpdateAsync(utilisateur);
                }
            }

            var client = await TrouverOuCreerClientAsync(model, utilisateur, utiliseCompte);
            var lignesCommande = articles.Select(article => new LigneCommande
            {
                ArticleServiceId = article.Id,
                Quantite = panier[article.Id],
                PrixUnitaireApplique = article.PrixUnitaire,
                SousTotal = article.PrixUnitaire * panier[article.Id]
            }).ToList();

            var sousTotal = lignesCommande.Sum(ligne => ligne.SousTotal);
            var remise = PanierViewModel.CalculerRemise(sousTotal);
            var commande = new Commande
            {
                CodeTicket = await GenererCodeTicketAsync(),
                DateCommande = DateTime.Now,
                DateRetraitPrevue = model.DateRetraitPrevue!.Value,
                ModeRetrait = model.ModeRetrait,
                Statut = "En attente",
                EstPaye = false,
                Total = sousTotal - remise,
                Client = client,
                LignesCommande = lignesCommande
            };

            _context.Commandes.Add(commande);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove(PanierController.SessionKey);
            return RedirectToAction(nameof(Recu), new { codeTicket = commande.CodeTicket });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Historique()
        {
            var utilisateur = await _userManager.GetUserAsync(User);
            if (utilisateur == null)
            {
                return Challenge();
            }

            var email = string.IsNullOrWhiteSpace(utilisateur.Email) ? null : utilisateur.Email.Trim();
            var telephone = string.IsNullOrWhiteSpace(utilisateur.PhoneNumber) ? null : utilisateur.PhoneNumber.Trim();

            var clients = _context.Clients
                .Where(client =>
                    (email != null && client.Email == email) ||
                    (telephone != null && client.Telephone == telephone))
                .Select(client => client.Id);

            var commandes = await _context.Commandes
                .AsNoTracking()
                .Include(commande => commande.Client)
                .Include(commande => commande.LignesCommande!)
                    .ThenInclude(ligne => ligne.ArticleService)
                .Where(commande => clients.Contains(commande.ClientId))
                .OrderByDescending(commande => commande.DateCommande)
                .ToListAsync();

            return View(commandes);
        }

        [HttpGet]
        public async Task<IActionResult> Recu(string? codeTicket)
        {
            if (string.IsNullOrWhiteSpace(codeTicket))
            {
                return NotFound();
            }

            var commande = await ChargerCommandeAsync(codeTicket.Trim());
            return commande == null ? NotFound() : View(commande);
        }

        [HttpGet]
        public async Task<IActionResult> Suivi(string? codeTicket)
        {
            var model = new SuiviCommandeViewModel
            {
                CodeTicket = codeTicket?.Trim()
            };

            if (!string.IsNullOrWhiteSpace(model.CodeTicket))
            {
                model.Commande = await ChargerCommandeAsync(model.CodeTicket);
                if (model.Commande == null)
                {
                    ModelState.AddModelError(nameof(model.CodeTicket), "Aucune commande ne correspond à ce code ticket.");
                }
            }

            return View(model);
        }

        private async Task<Commande?> ChargerCommandeAsync(string codeTicket)
        {
            return await _context.Commandes
                .AsNoTracking()
                .Include(commande => commande.Client)
                .Include(commande => commande.LignesCommande!)
                    .ThenInclude(ligne => ligne.ArticleService)
                .FirstOrDefaultAsync(commande => commande.CodeTicket == codeTicket);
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

        private static void RemplirInfosCompte(
            CheckoutViewModel model,
            ApplicationUser utilisateur,
            bool conserverSaisieFormulaire)
        {
            model.UtiliseCompte = true;
            model.NomComplet = utilisateur.NomComplet;
            model.Email = utilisateur.Email;

            if (!conserverSaisieFormulaire || string.IsNullOrWhiteSpace(model.Telephone))
            {
                model.Telephone = string.IsNullOrWhiteSpace(utilisateur.PhoneNumber)
                    ? null
                    : utilisateur.PhoneNumber.Trim();
            }

            // Pré-remplir l'adresse uniquement au chargement (GET), sans écraser une saisie vide/espaces au POST
            if (!conserverSaisieFormulaire)
            {
                model.Adresse = string.IsNullOrWhiteSpace(utilisateur.Adresse)
                    ? null
                    : utilisateur.Adresse.Trim();
            }
        }

        private async Task<Client> TrouverOuCreerClientAsync(
            CheckoutViewModel model,
            ApplicationUser? utilisateur,
            bool utiliseCompte)
        {
            string? email;
            string telephone = model.Telephone!.Trim();
            string nom;
            string prenom;
            string? adresse = string.IsNullOrWhiteSpace(model.Adresse) ? null : model.Adresse.Trim();

            if (utiliseCompte)
            {
                var nomParts = DecouperNom(utilisateur!.NomComplet);
                email = string.IsNullOrWhiteSpace(utilisateur.Email) ? null : utilisateur.Email.Trim();
                nom = nomParts.Nom;
                prenom = nomParts.Prenom;
            }
            else
            {
                email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
                nom = model.Nom!.Trim();
                prenom = model.Prenom!.Trim();
            }

            Client? client = null;
            if (email != null)
            {
                client = await _context.Clients.FirstOrDefaultAsync(c => c.Email == email);
            }

            if (client == null)
            {
                client = await _context.Clients.FirstOrDefaultAsync(c => c.Telephone == telephone);
            }

            if (client == null)
            {
                return new Client
                {
                    Nom = nom,
                    Prenom = prenom,
                    Telephone = telephone,
                    Email = email,
                    Adresse = adresse
                };
            }

            if (string.IsNullOrWhiteSpace(client.Email) && email != null)
            {
                client.Email = email;
            }

            if (string.IsNullOrWhiteSpace(client.Telephone) || client.Telephone == "Non renseigné")
            {
                client.Telephone = telephone;
            }

            if (!string.IsNullOrWhiteSpace(adresse))
            {
                client.Adresse = adresse;
            }

            return client;
        }

        private static (string Prenom, string Nom) DecouperNom(string? nomComplet)
        {
            var parties = (nomComplet ?? string.Empty)
                .Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            return parties.Length switch
            {
                0 => (string.Empty, string.Empty),
                1 => (string.Empty, parties[0]),
                _ => (parties[0], parties[1])
            };
        }

        private async Task RemplirResumeAsync(
            CheckoutViewModel model,
            Dictionary<int, int> panier,
            List<ArticleService>? articles = null)
        {
            articles ??= panier.Count == 0
                ? new List<ArticleService>()
                : await _context.ArticleServices
                    .AsNoTracking()
                    .Where(article => panier.Keys.Contains(article.Id))
                    .ToListAsync();

            var lignes = articles
                .Where(article => panier.TryGetValue(article.Id, out var quantite) && quantite > 0)
                .Select(article => new PanierLigneViewModel
                {
                    Article = article,
                    Quantite = panier[article.Id]
                })
                .ToList();

            model.Lignes = lignes;
            model.SousTotal = lignes.Sum(ligne => ligne.SousTotal);
            model.Remise = PanierViewModel.CalculerRemise(model.SousTotal);
            model.Total = model.SousTotal - model.Remise;
        }
    }
}
