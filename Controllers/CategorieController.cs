using GestionPressing.Data;
using GestionPressing.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace GestionPressing.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("admin/categories/[action]/{id?}")]

    public class CategorieController : Controller
    {
        private readonly PressingDbContext _context;

        public CategorieController(PressingDbContext context)
        {
            _context = context;
        }

        [HttpGet("/admin/categories")]
        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Categorie categorie)
        {
            if (!string.IsNullOrWhiteSpace(categorie.NomCategorie) &&
                _context.Categories.Any(c => c.NomCategorie.ToLower() == categorie.NomCategorie.Trim().ToLower()))
            {
                ModelState.AddModelError("NomCategorie", "Une catégorie portant ce nom existe déjà.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    categorie.NomCategorie = categorie.NomCategorie.Trim();
                    _context.Categories.Add(categorie);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Impossible d'enregistrer la catégorie pour le moment. Réessayez.");
                }
            }

            return View(categorie);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var categorie = _context.Categories.Find(id);
            if (categorie == null)
            {
                TempData["ErrorAlert"] = $"La catégorie #{id} est introuvable.";
                return RedirectToAction("Index");
            }
            return View(categorie);
        }

        [HttpPost]
        public IActionResult Edit(Categorie categorie)
        {
            if (!string.IsNullOrWhiteSpace(categorie.NomCategorie) &&
                _context.Categories.Any(c => c.Id != categorie.Id &&
                    c.NomCategorie.ToLower() == categorie.NomCategorie.Trim().ToLower()))
            {
                ModelState.AddModelError("NomCategorie", "Une autre catégorie porte déjà ce nom.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    categorie.NomCategorie = categorie.NomCategorie.Trim();
                    _context.Categories.Update(categorie);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "La modification n'a pas pu être enregistrée. Réessayez.");
                }
            }

            return View(categorie);
        }

        public IActionResult Delete(int id)
        {
            var categorie = _context.Categories.Find(id);
            if (categorie == null)
            {
                TempData["ErrorAlert"] = $"La catégorie #{id} est introuvable.";
                return RedirectToAction("Index");
            }

            bool contientArticles = _context.ArticleServices.Any(a => a.CategorieId == id);
            if (contientArticles)
            {
                TempData["ErrorAlert"] = "Impossible de supprimer cette catégorie car elle contient encore des articles.";
                return RedirectToAction("Index");
            }

            try
            {
                _context.Categories.Remove(categorie);
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                TempData["ErrorAlert"] = "Suppression impossible : cette catégorie est encore liée à des articles.";
            }

            return RedirectToAction("Index");
        }
    }
}
