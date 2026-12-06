using GestionPressing.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionPressing.Data
{
    public class PressingDbContext : DbContext
    {
        public PressingDbContext(DbContextOptions<PressingDbContext> options) : base(options)
        {
        }

        public DbSet<Categorie> Categories { get; set; }
        public DbSet<ArticleService> ArticleServices { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<LigneCommande> LignesCommande { get; set; }
    }
}
