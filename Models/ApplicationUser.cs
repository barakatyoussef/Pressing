using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GestionPressing.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string NomComplet { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Adresse { get; set; }

        public DateTime DateInscription { get; set; } = DateTime.Now;
    }
}
