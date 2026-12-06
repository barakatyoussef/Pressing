using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionPressing.Models
{
    public class ArticleService
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de l'article est obligatoire")]
        public string NomArticle { get; set; } = string.Empty;

        [Required]
        public string TypePrestation { get; set; } = "Lavage simple"; // Lavage simple, Lavage à sec, Repassage

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrixUnitaire { get; set; }

        public string? ImageUrl { get; set; }

        // Clé étrangère vers Categorie
        public int CategorieId { get; set; }
        [ForeignKey("CategorieId")]
        public Categorie? Categorie { get; set; }
    }
}
