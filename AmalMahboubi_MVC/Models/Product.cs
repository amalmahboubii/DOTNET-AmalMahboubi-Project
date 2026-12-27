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

        public decimal Price { get; set; }

        public int Quantity { get; set; }
        public int? CategoryId { get; set; }

        public Category? CategoryInfo { get; set; }
    }
}