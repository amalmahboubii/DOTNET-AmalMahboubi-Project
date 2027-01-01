# SmartStock — 20 notions, théorie + pratique

Projet : application de gestion de stock en ASP.NET Core MVC, C#, EF Core Code First et SQL Server. Les exemples ci-dessous pointent vers le code existant du projet.

## 1. Créer une table avec Code First
Créer un modèle dans Models, ajouter un DbSet au DbContext, puis créer et appliquer une migration. Ouvrir les anciennes migrations CreateProducts et AddCategories : Up() contient CreateTable(). Démonstration dans une base de test uniquement :
```csharp
public class Brand
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
```
Dans ApplicationDbContext : `public DbSet<Brand> Brands { get; set; } = null!;` puis `Add-Migration AddBrands`, `Update-Database`. Ne pas ajouter cet exercice à la base finale sans décision.

## 2. Ajouter une entité au DbContext
Fichier Data/ApplicationDbContext.cs : `public DbSet<Product> Products { get; set; } = null!;`
Le DbSet représente une collection d'entités et permet d'effectuer des requêtes sur les produits.

## 3. Modifier une colonne
Exemple d'exercice dans un projet/base de test : ajouter `[MaxLength(100)]` à Brand.Name, puis `Add-Migration ModifyBrandName` et `Update-Database`. Lire les opérations dans Up() avant de les appliquer.

## 4. Supprimer une colonne
Dans la même base de test, créer puis retirer une propriété Description, générer `Add-Migration RemoveBrandDescription` puis appliquer. La suppression d'une colonne peut effacer ses valeurs. Ne pas l'exécuter sur la base finale.

## 5. One-to-Many
Models/Product.cs : CategoryId (clé étrangère) et CategoryInfo (navigation). Une catégorie peut être liée à plusieurs produits. Voir la migration LinkProductCategory et les listes de catégories dans ProductsController.

## 6. HttpGet et HttpPost
ProductsController : `[HttpGet] Create()` affiche le formulaire. `[HttpPost] Create(Product product)` reçoit les valeurs et enregistre si ModelState est valide. Ici le paramètre POST est limité via Bind.

## 7. Vue Razor
Views/Products/Index.cshtml : `@model IEnumerable<Product>`, boucle foreach et affichage. Pour une vue d'exercice, créer une action Test() qui retourne View(), puis Views/Products/Test.cshtml.

## 8. Where()
ProductsController.Index : `query.Where(p => p.Quantity > 0)`. Dans le navigateur, cocher « En stock uniquement », cliquer Filtrer ; le filtre de recherche utilise aussi Where.

## 9. Authorize
ProductsController porte `[Authorize]` : les utilisateurs non connectés ne peuvent pas accéder aux produits. Se déconnecter puis essayer /Products.

## 10. Authorize par rôle
ProductsController.Create : `[Authorize(Roles = "Admin")]` protège GET et POST. User peut consulter la liste mais pas créer/modifier/supprimer. Tester /Products/Create avec un compte User.

## 11. AllowAnonymous
HomeController.Privacy porte `[AllowAnonymous]` : /Home/Privacy est accessible sans connexion. AccountController.Login porte également cet attribut.

## 12. Injection de DbContext
ProductsController reçoit ApplicationDbContext dans son constructeur et le stocke dans _context. Le service est enregistré dans Program.cs via AddDbContext.

## 13. Tag Helpers
Views/Products/Create.cshtml : `<input asp-for="Name" />`, formulaire `asp-action="Create"`. asp-for relie le champ à une propriété et asp-action génère l'URL vers l'action. asp-validation-for affiche les erreurs associées.

## 14. MVC
Models/Product.cs représente les données. Controllers/ProductsController.cs traite les requêtes. Views/Products/Index.cshtml affiche les produits.

## 15. CRUD
ProductsController : Create (ajouter), Index (lire), Edit (modifier), Delete/DeleteConfirmed (supprimer).

## 16. SaveChanges
ProductsController : `_context.Products.Add(product);` prépare l'ajout et `_context.SaveChanges();` l'enregistre en base.

## 17. Include
StockMovementsController : `_context.StockMovements.Include(m => m.Product).ToList()` charge les produits liés aux mouvements.

## 18. Validation
Models/Product.cs contient Required et Range. Controller : `ModelState.IsValid`. Un formulaire invalide revient à la vue sans enregistrer.

## 19. Authentification
Program.cs : AddIdentity configure UserManager, SignInManager et RoleManager. AccountController.Login appelle PasswordSignInAsync ; Identity contrôle les identifiants et crée le cookie de connexion. UseAuthentication identifie l'utilisateur, UseAuthorization contrôle l'accès.

## 20. Antiforgery
AccountController et ProductsController : `[ValidateAntiForgeryToken]` sur les POST. Les formulaires MVC avec Tag Helpers génèrent un jeton, vérifié avant modification, afin de réduire le risque de requêtes forgées depuis un autre site.

## Démonstration sécurité (2 min)
1. Se connecter Admin, afficher son rôle, aller sur Produits et afficher le formulaire Create.
2. Se déconnecter et ouvrir /Products : redirection Login.
3. Ouvrir /Home/Privacy sans connexion (AllowAnonymous).
4. Créer un compte User, consulter et filtrer les produits.
5. Essayer l'adresse /Products/Create : accès refusé, rôle Admin requis.
6. Reconnecter l'Admin, afficher un mouvement de stock et son produit lié.
