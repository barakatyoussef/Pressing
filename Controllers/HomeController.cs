using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GestionPressing.Models;
using GestionPressing.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionPressing.Controllers;

public class HomeController : Controller
{
    private readonly PressingDbContext _context;

    public HomeController(PressingDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? recherche,
        int? categorieId,
        string? typePrestation,
        decimal? prixMin,
        decimal? prixMax)
    {
        if (prixMin.HasValue && prixMax.HasValue && prixMin.Value > prixMax.Value)
        {
            ModelState.AddModelError(nameof(prixMax), "Le prix maximum doit être supérieur ou égal au prix minimum.");
        }

        var query = _context.ArticleServices
            .AsNoTracking()
            .Include(article => article.Categorie)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var terme = recherche.Trim();
            query = query.Where(article => article.NomArticle.Contains(terme));
        }

        if (categorieId.HasValue)
        {
            query = query.Where(article => article.CategorieId == categorieId.Value);
        }

        if (!string.IsNullOrWhiteSpace(typePrestation))
        {
            query = query.Where(article => article.TypePrestation == typePrestation);
        }

        if (prixMin.HasValue)
        {
            query = query.Where(article => article.PrixUnitaire >= prixMin.Value);
        }

        if (prixMax.HasValue)
        {
            query = query.Where(article => article.PrixUnitaire <= prixMax.Value);
        }

        var model = new CatalogueViewModel
        {
            Articles = await query.OrderBy(article => article.NomArticle).ToListAsync(),
            Categories = await _context.Categories.AsNoTracking()
                .OrderBy(categorie => categorie.NomCategorie)
                .ToListAsync(),
            Recherche = recherche,
            CategorieId = categorieId,
            TypePrestation = typePrestation,
            PrixMin = prixMin,
            PrixMax = prixMax
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
