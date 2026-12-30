using GestionPressing.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionPressing.Data
{
    public class PressingDbContext : IdentityDbContext<ApplicationUser>
    {
        public PressingDbContext(DbContextOptions<PressingDbContext> options) : base(options)
        {
        }

        public DbSet<Categorie> Categories { get; set; }
        public DbSet<ArticleService> ArticleServices { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<LigneCommande> LignesCommande { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Raccourcir uniquement les clés/index string d'Identity pour MySQL (< 1000 bytes)
            foreach (var prop in builder.Model.GetEntityTypes().SelectMany(e => e.GetProperties()))
            {
                if (prop.ClrType == typeof(string) && (prop.IsKey() || prop.IsForeignKey()))
                    prop.SetMaxLength(80);
                else if (prop.ClrType == typeof(string) && prop.IsIndex())
                    prop.SetMaxLength(191);
            }

            // Empêcher la suppression en cascade d'un article ou d'une catégorie utilisés
            foreach (var fk in builder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys())
                .Where(fk => fk.PrincipalEntityType.ClrType == typeof(ArticleService)
                          || fk.PrincipalEntityType.ClrType == typeof(Categorie)))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
