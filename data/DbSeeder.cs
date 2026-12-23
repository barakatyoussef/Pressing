using GestionPressing.Models;

namespace GestionPressing.Data
{
    public static class DbSeeder
    {
        public static void SeedCommandesDemo(PressingDbContext context)
        {
            SeedCatalogueDemo(context);

            // Ne rien faire si des commandes existent déjà
            if (context.Commandes.Any())
                return;

            // 1. Créer quelques clients de démonstration si la table est vide
            if (!context.Clients.Any())
            {
                var clientsDemo = new List<Client>
                {
                    new Client
                    {
                        Nom = "Bennani",
                        Prenom = "Sara",
                        Telephone = "0661123456",
                        Email = "sara@client.ma",
                        Adresse = "Rue Jura, Maarif, Casablanca"
                    },
                    new Client
                    {
                        Nom = "Alami",
                        Prenom = "Mehdi",
                        Telephone = "0662987654",
                        Email = "mehdi.alami@gmail.com",
                        Adresse = "Boulevard d'Anfa, Casablanca"
                    },
                    new Client
                    {
                        Nom = "Tazi",
                        Prenom = "Salma",
                        Telephone = "0663456789",
                        Email = "salma.tazi@outlook.com",
                        Adresse = "Quartier Gauthier, Casablanca"
                    }
                };

                context.Clients.AddRange(clientsDemo);
                context.SaveChanges();
            }

            var clients = context.Clients.ToList();
            var articles = context.ArticleServices.ToList();

            if (!clients.Any() || !articles.Any())
                return;

            var art1 = articles[0];
            var art2 = articles.Count > 1 ? articles[1] : articles[0];
            var art3 = articles.Count > 2 ? articles[2] : articles[0];

            var commandesDemo = new List<Commande>
            {
                new Commande
                {
                    CodeTicket = $"PRS-{DateTime.Now.Year}-001",
                    DateCommande = DateTime.Now.AddDays(-3),
                    DateRetraitPrevue = DateTime.Now.AddDays(-1),
                    ModeRetrait = "Magasin",
                    Statut = "Livré",
                    EstPaye = true,
                    ClientId = clients[0].Id,
                    LignesCommande = new List<LigneCommande>
                    {
                        new LigneCommande
                        {
                            ArticleServiceId = art1.Id,
                            Quantite = 2,
                            PrixUnitaireApplique = art1.PrixUnitaire,
                            SousTotal = art1.PrixUnitaire * 2
                        },
                        new LigneCommande
                        {
                            ArticleServiceId = art3.Id,
                            Quantite = 3,
                            PrixUnitaireApplique = art3.PrixUnitaire,
                            SousTotal = art3.PrixUnitaire * 3
                        }
                    }
                },
                new Commande
                {
                    CodeTicket = $"PRS-{DateTime.Now.Year}-002",
                    DateCommande = DateTime.Now.AddDays(-2),
                    DateRetraitPrevue = DateTime.Now.Date,
                    ModeRetrait = "Livraison",
                    Statut = "Prêt",
                    EstPaye = true,
                    ClientId = clients[1 % clients.Count].Id,
                    LignesCommande = new List<LigneCommande>
                    {
                        new LigneCommande
                        {
                            ArticleServiceId = art2.Id,
                            Quantite = 1,
                            PrixUnitaireApplique = art2.PrixUnitaire,
                            SousTotal = art2.PrixUnitaire
                        }
                    }
                },
                new Commande
                {
                    CodeTicket = $"PRS-{DateTime.Now.Year}-003",
                    DateCommande = DateTime.Now.AddDays(-1),
                    DateRetraitPrevue = DateTime.Now.AddDays(1),
                    ModeRetrait = "Magasin",
                    Statut = "Repassage",
                    EstPaye = false,
                    ClientId = clients[2 % clients.Count].Id,
                    LignesCommande = new List<LigneCommande>
                    {
                        new LigneCommande
                        {
                            ArticleServiceId = art3.Id,
                            Quantite = 5,
                            PrixUnitaireApplique = art3.PrixUnitaire,
                            SousTotal = art3.PrixUnitaire * 5
                        }
                    }
                },
                new Commande
                {
                    CodeTicket = $"PRS-{DateTime.Now.Year}-004",
                    DateCommande = DateTime.Now.AddHours(-6),
                    DateRetraitPrevue = DateTime.Now.AddDays(2),
                    ModeRetrait = "Livraison",
                    Statut = "En lavage",
                    EstPaye = true,
                    ClientId = clients[0].Id,
                    LignesCommande = new List<LigneCommande>
                    {
                        new LigneCommande
                        {
                            ArticleServiceId = art1.Id,
                            Quantite = 1,
                            PrixUnitaireApplique = art1.PrixUnitaire,
                            SousTotal = art1.PrixUnitaire
                        },
                        new LigneCommande
                        {
                            ArticleServiceId = art2.Id,
                            Quantite = 1,
                            PrixUnitaireApplique = art2.PrixUnitaire,
                            SousTotal = art2.PrixUnitaire
                        }
                    }
                },
                new Commande
                {
                    CodeTicket = $"PRS-{DateTime.Now.Year}-005",
                    DateCommande = DateTime.Now.AddHours(-1),
                    DateRetraitPrevue = DateTime.Now.AddDays(2),
                    ModeRetrait = "Magasin",
                    Statut = "En attente",
                    EstPaye = false,
                    ClientId = clients[1 % clients.Count].Id,
                    LignesCommande = new List<LigneCommande>
                    {
                        new LigneCommande
                        {
                            ArticleServiceId = art3.Id,
                            Quantite = 4,
                            PrixUnitaireApplique = art3.PrixUnitaire,
                            SousTotal = art3.PrixUnitaire * 4
                        }
                    }
                }
            };

            foreach (var cmd in commandesDemo)
            {
                cmd.Total = cmd.LignesCommande!.Sum(l => l.SousTotal);
            }

            context.Commandes.AddRange(commandesDemo);
            context.SaveChanges();
        }

        private static void SeedCatalogueDemo(PressingDbContext context)
        {
            var categoriesDemo = new[]
            {
                new Categorie
                {
                    NomCategorie = "Vêtements",
                    Description = "Vêtements du quotidien et tenues habillées."
                },
                new Categorie
                {
                    NomCategorie = "Linge de maison",
                    Description = "Draps, couettes et linge de maison."
                },
                new Categorie
                {
                    NomCategorie = "Textiles délicats",
                    Description = "Pièces délicates nécessitant un nettoyage adapté."
                }
            };

            var categories = context.Categories.ToList();
            foreach (var categorieDemo in categoriesDemo)
            {
                if (!categories.Any(c => string.Equals(
                    c.NomCategorie,
                    categorieDemo.NomCategorie,
                    StringComparison.OrdinalIgnoreCase)))
                {
                    categories.Add(categorieDemo);
                    context.Categories.Add(categorieDemo);
                }
            }

            context.SaveChanges();

            var articlesDemo = new[]
            {
                (Nom: "Chemise", Categorie: "Vêtements", Prestation: "Lavage + Repassage", Prix: 25m),
                (Nom: "Pantalon", Categorie: "Vêtements", Prestation: "Lavage simple", Prix: 30m),
                (Nom: "Costume", Categorie: "Textiles délicats", Prestation: "Lavage à sec", Prix: 120m),
                (Nom: "Robe de soirée", Categorie: "Textiles délicats", Prestation: "Lavage à sec", Prix: 100m),
                (Nom: "Draps (parure)", Categorie: "Linge de maison", Prestation: "Lavage + Repassage", Prix: 60m),
                (Nom: "Couette", Categorie: "Linge de maison", Prestation: "Lavage simple", Prix: 90m)
            };

            var nomsArticlesExistants = context.ArticleServices
                .Select(article => article.NomArticle)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var articleDemo in articlesDemo)
            {
                if (nomsArticlesExistants.Contains(articleDemo.Nom))
                    continue;

                var categorie = categories.First(c => string.Equals(
                    c.NomCategorie,
                    articleDemo.Categorie,
                    StringComparison.OrdinalIgnoreCase));

                context.ArticleServices.Add(new ArticleService
                {
                    NomArticle = articleDemo.Nom,
                    TypePrestation = articleDemo.Prestation,
                    PrixUnitaire = articleDemo.Prix,
                    CategorieId = categorie.Id
                });
            }

            context.SaveChanges();
        }
    }
}
