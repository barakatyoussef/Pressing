using System.ComponentModel.DataAnnotations;

namespace GestionPressing.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Le nom complet est obligatoire.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 100 caractères.")]
        public string NomComplet { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Format d'adresse email invalide.")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
        [StringLength(20)]
        public string? Telephone { get; set; }

        [StringLength(250, ErrorMessage = "L'adresse ne doit pas dépasser 250 caractères.")]
        public string? Adresse { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez confirmer votre mot de passe.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Les deux mots de passe ne correspondent pas.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
