using System.ComponentModel.DataAnnotations;

namespace GestionPressing.Models
{
    public class Categorie
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de la catégorie est obligatoire")]
        public string NomCategorie { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Relation 1..N avec ArticleService
        public ICollection<ArticleService>? Articles { get; set; }
    }
}
