using System.ComponentModel.DataAnnotations;

namespace AmalMahboubi_MVC.Models;

public class Brand
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = "";

   
}