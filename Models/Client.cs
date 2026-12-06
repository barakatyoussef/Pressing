using System.ComponentModel.DataAnnotations;

namespace GestionPressing.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; } = string.Empty;

        [Required]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        public string Telephone { get; set; } = string.Empty;

        public string? Email { get; set; }
        public string? Adresse { get; set; }
        public string? MotDePasse { get; set; }

        // Relation 1..N avec Commande
        public ICollection<Commande>? Commandes { get; set; }
    }
}
