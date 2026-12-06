using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionPressing.Models
{
    public class LigneCommande
    {
        [Key]
        public int Id { get; set; }

        public int Quantite { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrixUnitaireApplique { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal SousTotal { get; set; }

        // Clé étrangère vers Commande
        public int CommandeId { get; set; }
        [ForeignKey("CommandeId")]
        public Commande? Commande { get; set; }

        // Clé étrangère vers ArticleService
        public int ArticleServiceId { get; set; }
        [ForeignKey("ArticleServiceId")]
        public ArticleService? ArticleService { get; set; }
    }
}
