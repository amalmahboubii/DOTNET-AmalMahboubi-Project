using Microsoft.AspNetCore.Authorization;
using AmalMahboubi_MVC.Data;
using AmalMahboubi_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace AmalMahboubi_MVC.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalProducts = _context.Products.Count();
            ViewBag.TotalCategories = _context.Categories.Count();
            ViewBag.TotalSuppliers = User.IsInRole("Admin") ? _context.Suppliers.Count() : (int?)null;
            ViewBag.TotalStock = _context.Products.Sum(p => (long)p.Quantity);

            ViewBag.RecentMovements = _context.StockMovements
                .Include(m => m.Product)
                .OrderByDescending(m => m.Date)
                .Take(5)
                .ToList();

            return View();
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}