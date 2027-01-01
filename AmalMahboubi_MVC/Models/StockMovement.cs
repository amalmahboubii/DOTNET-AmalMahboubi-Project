using System;
using System.ComponentModel.DataAnnotations;

namespace AmalMahboubi_MVC.Models
{
    public class StockMovement
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [Required]
        [RegularExpression("Entree|Sortie", ErrorMessage = "Type de mouvement invalide.")]
        public string Type { get; set; } = "Entree";

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;
    }
}