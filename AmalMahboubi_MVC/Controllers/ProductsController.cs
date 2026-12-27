using Microsoft.AspNetCore.Mvc;
using AmalMahboubi_MVC.Data;
using AmalMahboubi_MVC.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AmalMahboubi_MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Afficher les produits
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        // Afficher le formulaire d'ajout
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(
                _context.Categories.ToList(), "Id", "Name");

            return View();
        }

        // Ajouter un produit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product)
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.Products.Find(id);

            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}