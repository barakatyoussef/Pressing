using System.Text.Json;
using GestionPressing.Data;
using GestionPressing.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionPressing.Controllers
{
    public class PanierController : Controller
    {
        internal const string SessionKey = "PressingPro.Panier";

        private readonly PressingDbContext _context;

        public PanierController(PressingDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var panier = LirePanier();
            var articles = panier.Count == 0
                ? new List<ArticleService>()
                : await _context.ArticleServices
                    .AsNoTracking()
                    .Include(article => article.Categorie)
                    .Where(article => panier.Keys.Contains(article.Id))
                    .ToListAsync();

            var idsDisponibles = articles.Select(article => article.Id).ToHashSet();
            var idsSupprimes = panier.Keys.Where(id => !idsDisponibles.Contains(id)).ToList();
            foreach (var id in idsSupprimes)
            {
                panier.Remove(id);
            }

            if (idsSupprimes.Count > 0)
            {
                EnregistrerPanier(panier);
                TempData["PanierMessage"] = "Un ou plusieurs articles ne sont plus disponibles et ont été retirés du panier.";
            }

            var model = new PanierViewModel
            {
                Lignes = articles
                    .Where(article => panier.TryGetValue(article.Id, out var quantite) && quantite > 0)
                    .Select(article => new PanierLigneViewModel
                    {
                        Article = article,
                        Quantite = panier[article.Id]
                    })
                    .ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ajouter(int articleId)
        {
            if (!await _context.ArticleServices.AnyAsync(article => article.Id == articleId))
            {
                return NotFound();
            }

            var panier = LirePanier();
            panier.TryGetValue(articleId, out var quantite);
            if (quantite < int.MaxValue)
            {
                panier[articleId] = quantite + 1;
                EnregistrerPanier(panier);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Modifier(int articleId, int variation)
        {
            if (variation is not (1 or -1))
            {
                return BadRequest();
            }

            var panier = LirePanier();
            if (panier.TryGetValue(articleId, out var quantite))
            {
                if (variation > 0 && quantite < int.MaxValue)
                {
                    panier[articleId] = quantite + 1;
                }
                else if (variation < 0 && quantite <= 1)
                {
                    panier.Remove(articleId);
                }
                else if (variation < 0)
                {
                    panier[articleId] = quantite - 1;
                }

                EnregistrerPanier(panier);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Supprimer(int articleId)
        {
            var panier = LirePanier();
            if (panier.Remove(articleId))
            {
                EnregistrerPanier(panier);
            }

            return RedirectToAction(nameof(Index));
        }

        internal static Dictionary<int, int> LirePanier(HttpContext context)
        {
            var json = context.Session.GetString(SessionKey);
            return string.IsNullOrWhiteSpace(json)
                ? new Dictionary<int, int>()
                : JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>();
        }

        private Dictionary<int, int> LirePanier()
        {
            return LirePanier(HttpContext);
        }

        private void EnregistrerPanier(Dictionary<int, int> panier)
        {
            HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(panier));
        }
    }
}
