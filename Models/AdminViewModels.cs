using System.ComponentModel.DataAnnotations;

namespace GestionPressing.Models
{
    public class AdminDashboardViewModel
    {
        public decimal ChiffreAffairesEncaisse { get; set; }
        public decimal MontantEnAttentePaiement { get; set; }
        public int TotalCommandes { get; set; }
        public int CommandesEnCoursAtelier { get; set; }
        public int CommandesPretes { get; set; }
        public int TotalClients { get; set; }

        public Dictionary<string, int> RepartitionStatuts { get; set; } = new();
        public List<TopArticleStat> TopArticles { get; set; } = new();
        public List<Commande> DernieresCommandes { get; set; } = new();
    }

    public class TopArticleStat
    {
        public string NomArticle { get; set; } = string.Empty;
        public string TypePrestation { get; set; } = string.Empty;
        public int QuantiteTotale { get; set; }
        public decimal ChiffreAffaires { get; set; }
    }

    public class CommandeComptoirViewModel
    {
        [Required(ErrorMessage = "Le nom du client est obligatoire.")]
        [StringLength(60)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom du client est obligatoire.")]
        [StringLength(60)]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le numéro de téléphone est obligatoire.")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Le numéro doit contenir exactement 10 chiffres sans +212 (ex: 0657890076).")]
        public string Telephone { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Adresse { get; set; }

        [Required]
        public string ModeRetrait { get; set; } = "Magasin";

        [Required(ErrorMessage = "La date de retrait prévue est obligatoire.")]
        [DataType(DataType.Date)]
        public DateTime DateRetraitPrevue { get; set; } = DateTime.Today.AddDays(2);

        public bool EstPaye { get; set; } = true;

        public List<ComptoirLigneInput> Lignes { get; set; } = new();
    }

    public class ComptoirLigneInput
    {
        public int ArticleServiceId { get; set; }
        public string NomArticle { get; set; } = string.Empty;
        public string TypePrestation { get; set; } = string.Empty;
        public string? CategorieNom { get; set; }
        public decimal PrixUnitaire { get; set; }
        public int Quantite { get; set; }
    }
}
