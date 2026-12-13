using System.ComponentModel.DataAnnotations;

namespace GestionPressing.Models
{
    public class Categorie
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de la catégorie est obligatoire.")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 80 caractères.")]
        public string NomCategorie { get; set; } = string.Empty;

        
        [StringLength(250, ErrorMessage = "La description ne doit pas dépasser 250 caractères.")]
        public string? Description { get; set; }

        // Relation 1..N avec ArticleService
        public ICollection<ArticleService>? Articles { get; set; }
    }
}
