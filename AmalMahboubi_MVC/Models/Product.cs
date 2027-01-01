using System.ComponentModel.DataAnnotations;

namespace AmalMahboubi_MVC.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "Le prix doit être positif ou nul.")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "La quantité doit être positive ou nulle.")]
        public int Quantity { get; set; }
        public int? CategoryId { get; set; }

        public Category? CategoryInfo { get; set; }
    }
}