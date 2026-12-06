using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionPressing.Models
{
    public class Commande
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CodeTicket { get; set; } = string.Empty; // Ex: PRS-2026-001

        public DateTime DateCommande { get; set; } = DateTime.Now;
        public DateTime DateRetraitPrevue { get; set; }

        public string ModeRetrait { get; set; } = "Magasin"; // Magasin ou Livraison
        public string Statut { get; set; } = "En attente"; // En attente, En lavage, Repassage, Prêt, Livré
        public bool EstPaye { get; set; } = false;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        // Clé étrangère vers Client
        public int ClientId { get; set; }
        [ForeignKey("ClientId")]
        public Client? Client { get; set; }

        // Relation 1..N avec LigneCommande
        public ICollection<LigneCommande>? LignesCommande { get; set; }
    }
}
