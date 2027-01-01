using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AmalMahboubi_MVC.Data;
using AmalMahboubi_MVC.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AmalMahboubi_MVC.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Afficher les produits
        [HttpGet]
        public IActionResult Index(string? search, bool inStockOnly = false)
        {
            var query = _context.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.Name.Contains(term) || p.Category.Contains(term));
            }
            if (inStockOnly)
                query = query.Where(p => p.Quantity > 0);

            ViewBag.Search = search;
            ViewBag.InStockOnly = inStockOnly;
            var products = query.OrderBy(p => p.Name).ToList();
            return View(products);
        }

        // Afficher le formulaire d'ajout
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(
                _context.Categories.ToList(), "Id", "Name");

            return View();
        }

        // Ajouter un produit
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,CategoryId,Price,Quantity")] Product product)
        {
            var category = _context.Categories.Find(product.CategoryId);

            if (category == null)
            {
                ModelState.AddModelError("CategoryId",
                    "Choisissez une catégorie.");
            }
            else
            {
                product.Category = category.Name;
                ModelState.Remove("Category");
            }

            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(
                _context.Categories.ToList(), "Id", "Name");

            return View(product);
        }

        // Afficher le formulaire de modification
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(
                _context.Categories.ToList(),
                "Id", "Name", product.CategoryId);

            return View(product);
        }

        // Modifier un produit
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([Bind("Id,Name,CategoryId,Price,Quantity")] Product product)
        {
            var category = _context.Categories.Find(product.CategoryId);

            if (category == null)
            {
                ModelState.AddModelError("CategoryId",
                    "Choisissez une catégorie.");
            }
            else
            {
                product.Category = category.Name;
                ModelState.Remove("Category");
            }

            if (ModelState.IsValid)
            {
                var ancienProduit = _context.Products.Find(product.Id);

                if (ancienProduit == null)
                {
                    return NotFound();
                }

                ancienProduit.Name = product.Name;
                ancienProduit.Category = product.Category;
                ancienProduit.CategoryId = product.CategoryId;
                ancienProduit.Price = product.Price;
                ancienProduit.Quantity = product.Quantity;

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(
                _context.Categories.ToList(), "Id", "Name");

            return View(product);
        }

        // Afficher la confirmation de suppression
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // Supprimer un produit
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.Products.Find(id);

            if (product != null)
            {
                if (_context.StockMovements.Any(m => m.ProductId == id))
                {
                    TempData["Error"] = "Impossible de supprimer un produit ayant un historique de mouvements.";
                    return RedirectToAction("Index");
                }

                _context.Products.Remove(product);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}