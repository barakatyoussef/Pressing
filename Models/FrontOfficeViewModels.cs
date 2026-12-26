using System.ComponentModel.DataAnnotations;

namespace GestionPressing.Models
{
    public class CatalogueViewModel
    {
        public IReadOnlyList<ArticleService> Articles { get; set; } = Array.Empty<ArticleService>();
        public IReadOnlyList<Categorie> Categories { get; set; } = Array.Empty<Categorie>();
        public string? Recherche { get; set; }
        public int? CategorieId { get; set; }
        public string? TypePrestation { get; set; }
        public decimal? PrixMin { get; set; }
        public decimal? PrixMax { get; set; }
    }

    public class PanierLigneViewModel
    {
        public ArticleService Article { get; set; } = new();
        public int Quantite { get; set; }
        public decimal SousTotal => Article.PrixUnitaire * Quantite;
    }

    public class PanierViewModel
    {
        public const decimal SeuilRemise = 100m;
        public const decimal TauxRemise = 10m;

        public static decimal CalculerRemise(decimal sousTotal)
        {
            if (sousTotal < SeuilRemise) return 0m;
            return Math.Round(sousTotal * TauxRemise / 100m, 2, MidpointRounding.AwayFromZero);
        }
        public List<PanierLigneViewModel> Lignes { get; set; } = new();
        public int NombreArticles => Lignes.Sum(ligne => ligne.Quantite);
        public decimal SousTotal => Lignes.Sum(ligne => ligne.SousTotal);
        public decimal Remise => CalculerRemise(SousTotal);
        public decimal Total => SousTotal - Remise;
    }

    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "La date de retrait est obligatoire.")]
        [DataType(DataType.Date)]
        public DateTime? DateRetraitPrevue { get; set; }

        [Required(ErrorMessage = "Le mode de retrait est obligatoire.")]
        public string ModeRetrait { get; set; } = string.Empty;

        public string? NomComplet { get; set; }

        [StringLength(100)]
        public string? Nom { get; set; }

        [StringLength(100)]
        public string? Prenom { get; set; }

        [StringLength(20)]
        public string? Telephone { get; set; }

        [EmailAddress(ErrorMessage = "L'adresse email est invalide.")]
        public string? Email { get; set; }

        [StringLength(250)]
        public string? Adresse { get; set; }

        public bool UtiliseCompte { get; set; }
        public List<PanierLigneViewModel> Lignes { get; set; } = new();
        public decimal SousTotal { get; set; }
        public decimal Remise { get; set; }
        public decimal Total { get; set; }
    }

    public class SuiviCommandeViewModel
    {
        public string? CodeTicket { get; set; }
        public Commande? Commande { get; set; }
    }
}
