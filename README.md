# 🧺 PressingNet — Application Web de Gestion de Pressing

Application web complète de gestion d'atelier de pressing et de commandes en ligne, développée avec **ASP.NET Core MVC**, **Entity Framework Core**, **ASP.NET Core Identity**, **MySQL** et **Tailwind CSS**.

---

## 📋 Présentation du projet

**PressingNet** digitalise l'ensemble du cycle d'exploitation d'un pressing moderne à travers deux espaces distincts et sécurisés :
* **Espace Public & Client :** Consultation du catalogue de prestations, panier dynamique avec calcul automatique des remises, passage de commande en ligne (retrait en magasin ou livraison à domicile), suivi en temps réel par numéro de ticket (`PRS-YYYY-XXXXXX`), historique personnel et impression de reçu au format A4.
* **Espace Administrateur (`/admin`) :** Tableau de bord analytique (LINQ), suivi du flux de production en atelier, encaissement, saisie rapide de commandes au comptoir avec reconnaissance automatique des clients existants, et gestion sécurisée du catalogue.

---

## ✨ Fonctionnalités principales

### 1. Espace Public & Client
* **Catalogue interactif :** Filtrage par catégorie (*Vêtements*, *Linge de maison*, *Textiles délicats*, *Costumes & Soirée*, *Tapis & Cuir*) et recherche instantanée.
* **Panier dynamique (Session) :** Ajout, modification des quantités, suppression d'articles et application automatique d'une **remise fidélité de −10 % dès 100,00 DH** d'achats.
* **Validation de commande (Checkout) :** Choix du mode de retrait (*Magasin* ou *Livraison*), sélection de la date de retrait prévue, pré-remplissage intelligent pour les utilisateurs connectés et génération d'un reçu imprimable A4.
* **Suivi de ticket sans compte :** Recherche publique via le code ticket unique (`PRS-2026-XXXXXX`) affichant l'étape actuelle dans l'atelier.
* **Espace Membre :** Inscription, connexion et consultation de l'historique complet des commandes.

### 2. Espace Administrateur (`/admin`)
* **Dashboard Analytique (LINQ) :**
  * Chiffre d'affaires encaissé (`EstPaye == true` hors commandes annulées).
  * Montant total en attente de règlement.
  * Répartition en temps réel des commandes par étape de l'atelier.
  * Classement des **Top 5 articles/prestations** les plus demandés.
* **Gestion du Workflow Atelier :**
  * Progression fluide des tickets : `En attente` $\rightarrow$ `En lavage` $\rightarrow$ `Repassage` $\rightarrow$ `Prêt` $\rightarrow$ `Livré` (ou `Annulée`).
  * Bascule rapide de l'état de paiement (`Payé` / `Non payé`).
  * Suppression sécurisée réservée uniquement aux commandes `En attente` ou `Annulée`.
* **Commande Comptoir (Sur place) :**
  * Saisie rapide d'un dépôt au comptoir avec calcul dynamique du total et de la remise.
  * **Auto-complétion client :** Saisir un numéro de téléphone existant (`06XXXXXXXX`) charge automatiquement le nom, le prénom et l'adresse du client.
* **Gestion du Catalogue (CRUD) :**
  * Ajout, modification et suppression des **Catégories** et **Articles / Services** avec upload d'images dans `wwwroot/images/articles/`.

---

## 🛡️ Règles de gestion & Sécurité

* **Authentification & Rôles :** Gestion des accès via **ASP.NET Core Identity** avec séparation stricte des rôles (`Admin` et `Client`) et protection CSRF (`[ValidateAntiForgeryToken]`).
* **Validation stricte côté serveur :**
  * Numéro de téléphone marocain au format exact de 10 chiffres commençant par `0` (`^0\d{9}$`, sans `+212`).
  * Adresse obligatoire et valide (au moins 3 caractères alphanumériques, rejet des chaînes vides ou espaces) lorsque le mode `Livraison` est sélectionné.
  * Date de retrait prévue obligatoirement supérieure ou égale à la date du jour.
* **Intégrité référentielle (`DeleteBehavior.Restrict`) :** Impossible de supprimer un article utilisé dans une commande ou une catégorie contenant encore des articles.
* **Historisation des tarifs (`PrixUnitaireApplique`) :** Le prix unitaire est figé dans `LigneCommande` au moment de la validation ; une modification ultérieure du tarif catalogue n'altère jamais les reçus passés.

---

## 🛠️ Stack Technique & Architecture

* **Backend :** C# / ASP.NET Core MVC (.NET 8+)
* **ORM & Base de données :** Entity Framework Core & MySQL (Pomelo / MySql.EntityFrameworkCore)
* **Sécurité :** ASP.NET Core Identity & .NET User Secrets
* **Frontend :** Razor Views (`.cshtml`), Tailwind CSS, JavaScript Vanilla, feuille de style `@media print` optimisée A4

```text
GestionPressing/
├── Controllers/
│   ├── AdminController.cs           # Dashboard LINQ, workflow atelier, commande comptoir
│   ├── ArticleServiceController.cs  # CRUD articles & gestion des images
│   ├── AuthController.cs            # Login, Register, Logout, AccessDenied
│   ├── CategorieController.cs       # CRUD catégories
│   ├── CommandeController.cs        # Checkout, reçu A4, suivi ticket, historique
│   ├── HomeController.cs            # Accueil & catalogue public
│   └── PanierController.cs          # Gestion du panier en session
├── Data/
│   ├── PressingDbContext.cs         # Contexte EF Core & règles DeleteBehavior.Restrict
│   └── DbSeeder.cs                  # Initialisation automatique du catalogue, images & démo
├── Models/                          # Entités métier & ViewModels
├── Views/                           # Vues Razor & Layouts (_Layout, _AdminLayout)
└── wwwroot/
    └── images/articles/             # Visuels du catalogue synchronisés avec DbSeeder
```

---

## 🚀 Installation et Lancement

### Prérequis
* [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
* Serveur **MySQL** local (WAMP, XAMPP, Laragon ou MySQL Server)

### Étapes d'installation

1. **Cloner le dépôt :**
   ```bash
   git clone [https://github.com/barakatyoussef/GestionPressing.git](https://github.com/barakatyoussef/GestionPressing.git)
   cd GestionPressing
   ```

2. **Vérifier la chaîne de connexion MySQL :**
   Dans `appsettings.json`, adapter si nécessaire les paramètres de connexion à votre serveur MySQL local :
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=GestionPressingDb;User=root;Password=;"
   }
   ```

3. **Configurer les identifiants Administrateur (`User Secrets`) :**
   *(Adapter les clés selon la configuration dans `Program.cs`)*
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "AdminSettings:Email" "admin@pressing.ma"
   dotnet user-secrets set "AdminSettings:Password" "Admin123!"
   ```

4. **Créer la base de données et appliquer les migrations :**
   ```bash
   dotnet ef database update
   ```

5. **Lancer l'application :**
   ```bash
   dotnet run
   ```
   Au premier démarrage, `DbSeeder` peuple automatiquement les **5 catégories**, les **9 articles** avec leurs images (`wwwroot/images/articles/`), ainsi que des clients et commandes de démonstration.

---

## 👨‍💻 Réalisé par

* **Youssef Barakat** — [@barakatyoussef](https://github.com/barakatyoussef)
* **Houssam Bahmou** [@bahmouhoussam](https://github.com/Houssame00)

*Projet académique — 4ème année Ingénierie Informatique et Réseaux (4IIR), École Marocaine des Sciences de l'Ingénieur (EMSI) Casablanca.*
