using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AmalMahboubi_MVC.Data;
using AmalMahboubi_MVC.Models;

namespace AmalMahboubi_MVC.Controllers
{
    [Authorize]
    public class StockMovementsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StockMovementsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var movements = _context.StockMovements
                .Include(m => m.Product)
                .ToList();

            return View(movements);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Products = new SelectList(
                _context.Products.ToList(), "Id", "Name");

            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("ProductId,Type,Quantity")] StockMovement movement)
        {
            var product = _context.Products.Find(movement.ProductId);

            if (product == null || movement.Quantity <= 0)
            {
                ModelState.AddModelError("", "Données invalides.");
            }
            else if (movement.Type == "Sortie" &&
                     product.Quantity < movement.Quantity)
            {
                ModelState.AddModelError("Quantity", "Stock insuffisant.");
            }
            else if (movement.Type == "Entree" && product.Quantity > int.MaxValue - movement.Quantity)
            {
                ModelState.AddModelError("Quantity", "Quantité trop élevée.");
            }
            else if (ModelState.IsValid)
            {
                if (movement.Type == "Entree")
                    product.Quantity += movement.Quantity;
                else if (movement.Type == "Sortie")
                    product.Quantity -= movement.Quantity;

                movement.Date = DateTime.Now;

                _context.StockMovements.Add(movement);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Products = new SelectList(
                _context.Products.ToList(), "Id", "Name",
                movement.ProductId);

            return View(movement);
        }
    }
}