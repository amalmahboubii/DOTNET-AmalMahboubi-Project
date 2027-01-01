using System.ComponentModel.DataAnnotations;

namespace AmalMahboubi_MVC.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit avoir entre 8 et 100 caractères.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
