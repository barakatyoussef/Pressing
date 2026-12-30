using GestionPressing.Data;
using GestionPressing.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace GestionPressing.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("admin/articles/[action]/{id?}")]
    public class ArticleServiceController : Controller
    {
        private readonly PressingDbContext _context;
        private readonly IWebHostEnvironment _env;

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxImageBytes = 2 * 1024 * 1024; // 2 Mo

        public ArticleServiceController(PressingDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        [HttpGet("/admin/articles")]
        public IActionResult Index()
        {
            var articles = _context.ArticleServices.Include(a => a.Categorie).ToList();
            return View(articles);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "NomCategorie");
            return View();
        }

        [HttpPost]
        public IActionResult Create(ArticleService article, IFormFile? imageFile)
        {
            ValidateImage(imageFile);

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        article.ImageUrl = SaveImage(imageFile);
                    }

                    _context.ArticleServices.Add(article);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Impossible d'enregistrer l'article dans la base de données.");
                }
            }

            if (imageFile != null && ModelState.ContainsKey("imageFile") == false)
            {
                ModelState.AddModelError("imageFile", "Par sécurité, veuillez sélectionner à nouveau votre photo.");
            }

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "NomCategorie", article.CategorieId);
            return View(article);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var article = _context.ArticleServices.Find(id);
            if (article == null)
            {
                TempData["ErrorAlert"] = $"L'article #{id} est introuvable.";
                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "NomCategorie", article.CategorieId);
            return View(article);
        }

        [HttpPost]
        public IActionResult Edit(ArticleService article, IFormFile? imageFile)
        {
            ValidateImage(imageFile);

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        article.ImageUrl = SaveImage(imageFile);
                    }

                    _context.ArticleServices.Update(article);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "La modification de l'article a échoué. Réessayez.");
                }
            }

            if (imageFile != null && ModelState.ContainsKey("imageFile") == false)
            {
                ModelState.AddModelError("imageFile", "Par sécurité, veuillez sélectionner à nouveau la nouvelle photo.");
            }

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "NomCategorie", article.CategorieId);
            return View(article);
        }

        public IActionResult Delete(int id)
        {
            var article = _context.ArticleServices.Find(id);
            if (article == null)
            {
                TempData["ErrorAlert"] = $"L'article #{id} est introuvable.";
                return RedirectToAction("Index");
            }

            bool estUtilise = _context.Commandes.Any(c => c.LignesCommande.Any(l => l.ArticleServiceId == id));
            if (estUtilise)
            {
                TempData["ErrorAlert"] = "Impossible de supprimer cet article car il est déjà utilisé dans une commande.";
                return RedirectToAction("Index");
            }

            try
            {
                _context.ArticleServices.Remove(article);
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                TempData["ErrorAlert"] = "Suppression impossible : cet article est utilisé dans une commande.";
            }

            return RedirectToAction("Index");
        }

        private void ValidateImage(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0) return;

            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                ModelState.AddModelError("imageFile", "Format d'image non supporté (utilisez PNG, JPG ou WEBP).");
            }
            else if (imageFile.Length > MaxImageBytes)
            {
                ModelState.AddModelError("imageFile", "L'image dépasse la taille maximale autorisée (2 Mo).");
            }
        }

        private string SaveImage(IFormFile imageFile)
        {
            string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "articles");
            Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                imageFile.CopyTo(fileStream);
            }

            return "/images/articles/" + uniqueFileName;
        }
    }
}
