# SmartStock — Gestion de stock
**Amal Mahboubi** | ASP.NET Core MVC · C# · .NET 10 · EF Core Code First · SQL Server LocalDB

## Lancer le projet (Windows / Visual Studio)
1. Extraire tout le ZIP. Garder une copie du projet original et une sauvegarde de la base SQL Server avant toute migration.
2. Vérifier que le SDK .NET 10 et SQL Server LocalDB sont installés (comme pour la version précédente).
3. Fermer les instances précédentes de SmartStock. Double-cliquer **01_Installer.cmd**. Il restaure les dépendances, compile, génère la migration `AddIdentity` si nécessaire, applique les migrations et propose de créer le premier administrateur. Saisir son email puis un **mot de passe personnel** d'au moins 8 caractères, avec majuscule, minuscule, chiffre et symbole. Les caractères du mot de passe ne s'affichent pas dans le terminal, c'est normal. Aucun mot de passe n'est fourni ou inscrit dans le dépôt. Si un Admin existe déjà, l'installation le conserve.
4. Après le message de succès, ouvrir `AmalMahboubi_Solution.slnx` dans Visual Studio et lancer le profil **https**, ou double-cliquer **02_Lancer.cmd**. Ouvrir https://localhost:7086. Si le certificat local n'est pas approuvé, exécuter `dotnet dev-certs https --trust` puis accepter la fenêtre de confiance du système. Pour la démonstration sur la même machine, le profil **http** reste disponible sur http://localhost:5107.
5. Se connecter au compte Admin créé. Pour essayer User, se déconnecter puis utiliser « S'inscrire » avec un autre email (disponible uniquement en environnement Development).

Base par défaut : `DB_AmalMahboubi` (connexion d'origine conservée dans `appsettings.json`). Ne pas supprimer ni réinitialiser sa base existante.

### Alternative dans Visual Studio
Dans **Outils > Gestionnaire de package NuGet > Console du gestionnaire de package**, sélectionner le projet `AmalMahboubi_MVC`, puis :
```powershell
Add-Migration AddIdentity -Context ApplicationDbContext
Update-Database -Context ApplicationDbContext
```
Ne pas relancer `Add-Migration` si elle a déjà été créée. Contrôler que la migration ajoute les tables Identity sans supprimer/modifier les tables métier. Dans un terminal ouvert dans le dossier de projet :
```powershell
dotnet run --no-launch-profile -- --create-admin
```

## Fonctionnalités
- Tableau de bord et cinq tables métier existantes : Products, Categories, Suppliers, Clients, StockMovements.
- CRUD produits, catégories, fournisseurs et clients (Admin).
- Entrées/sorties de stock et historique avec contrôle de quantité.
- Filtrer les produits par nom/catégorie et afficher seulement les produits disponibles.
- Authentification via ASP.NET Core Identity : compte, mot de passe haché par Identity, cookie, connexion et déconnexion.
- Rôles : Admin gère les données ; User consulte produits, catégories, mouvements et tableau de bord. Les coordonnées clients/fournisseurs sont réservées à Admin.
- Inscription publique pour compte User uniquement en Development. En production, elle reste désactivée. Pas de fonction de réinitialisation de mot de passe ou d'email de confirmation pour ce projet pédagogique.
- Protection des actions serveur par Authorize/roles et des formulaires POST par jeton antiforgery. Les boutons réservés aux administrateurs sont également masqués.
- Page publique À propos et page de refus d'accès.

La migration Identity génère les tables de sécurité en plus des cinq tables métier (le nombre exact des tables Identity dépend du modèle généré). Les neuf migrations métier d'origine sont conservées. La nouvelle migration doit être générée sur l'ordinateur équipé du SDK .NET 10, par l'installateur ou la console Visual Studio.

## Préparation à la présentation
Voir [GUIDE_ORAL.md](GUIDE_ORAL.md) : questions, fichiers et démonstrations.

## Vérifications à réaliser localement
- [ ] Compilation réussie, migration AddIdentity générée et appliquée.
- [ ] Connexion Admin, liste et création/édition des produits.
- [ ] Inscription User, connexion et filtre produits.
- [ ] User : accès direct à /Products/Create refusé ; /Clients et /Suppliers refusés.
- [ ] Déconnecté : /Products redirige vers Login ; /Home/Privacy est publique.
- [ ] Stock : une entrée augmente la quantité, une sortie valable la diminue, une sortie supérieure au stock est refusée.
- [ ] Suppression d'un produit avec historique ou d'une catégorie utilisée : refus avec message.
- [ ] Vérifier que les anciennes données sont toujours présentes.

Ce ZIP a été vérifié statiquement. L'environnement de préparation ne dispose pas du SDK .NET ni de SQL Server LocalDB : la compilation, la migration et les tests d'exécution doivent être effectués sur Windows. En cas d'erreur, conserver la console et ne pas supprimer la base.

## Dépôt GitHub
Copier les fichiers de cette version dans le dossier du dépôt local existant (sans supprimer son dossier caché `.git`), générer/appliquer la migration et tester. Puis vérifier les changements avec `git status`, ajouter les fichiers et la nouvelle migration, committer et pousser dans la branche souhaitée. Ne jamais committer les identifiants/mots de passe ni les fichiers de base de données.
