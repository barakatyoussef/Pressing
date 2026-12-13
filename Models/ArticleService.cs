using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionPressing.Models
{
    public class ArticleService
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de l'article est obligatoire.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 100 caractères.")]
        public string NomArticle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez choisir un type de prestation.")]
        public string TypePrestation { get; set; } = "Lavage simple"; // Lavage simple, Lavage à sec, Repassage

        [Required(ErrorMessage = "Le prix unitaire est obligatoire.")]
        [Range(typeof(decimal), "1", "10000", ErrorMessage = "Le prix doit être compris entre 1 et 10 000 DH.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrixUnitaire { get; set; }

        public string? ImageUrl { get; set; }

        // Clé étrangère vers Categorie
        [Required(ErrorMessage = "Veuillez sélectionner une catégorie.")]
        [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner une catégorie valide.")]
        public int CategorieId { get; set; }

        [ForeignKey("CategorieId")]
        [ValidateNever]
        public Categorie? Categorie { get; set; }
    }
}
