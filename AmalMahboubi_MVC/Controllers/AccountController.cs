using AmalMahboubi_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AmalMahboubi_MVC.Controllers;

[Authorize]
public class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _users;
    private readonly SignInManager<IdentityUser> _signIn;
    private readonly RoleManager<IdentityRole> _roles;
    private readonly IWebHostEnvironment _environment;
    private readonly IConfiguration _configuration;

    public AccountController(UserManager<IdentityUser> users,
        SignInManager<IdentityUser> signIn, RoleManager<IdentityRole> roles,
        IWebHostEnvironment environment, IConfiguration configuration)
    {
        _users = users;
        _signIn = signIn;
        _roles = roles;
        _environment = environment;
        _configuration = configuration;
    }

    // Inscription publique uniquement pour la démonstration locale.
    private bool CanRegister => _environment.IsDevelopment()
        && _configuration.GetValue<bool>("Security:AllowSelfRegistration");

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        ViewBag.CanRegister = CanRegister;
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        ViewBag.CanRegister = CanRegister;
        if (!ModelState.IsValid) return View(model);

        var result = await _signIn.PasswordSignInAsync(
            model.Email.Trim(), model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);

            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Connexion impossible. Vérifiez vos identifiants ou réessayez plus tard.");
        return View(model);
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (!CanRegister) return NotFound();
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!CanRegister) return NotFound();
        if (!ModelState.IsValid) return View(model);

        // Rôle imposé par le serveur : jamais de rôle Admin depuis un formulaire.
        if (!await _roles.RoleExistsAsync("User"))
        {
            ModelState.AddModelError(string.Empty, "L'administrateur doit d'abord initialiser l'application.");
            return View(model);
        }

        var user = new IdentityUser { UserName = model.Email.Trim(), Email = model.Email.Trim() };
        var result = await _users.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            var assignment = await _users.AddToRoleAsync(user, "User");
            if (assignment.Succeeded)
            {
                await _signIn.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }
            await _users.DeleteAsync(user);
            ModelState.AddModelError(string.Empty, "Impossible de terminer l'inscription.");
        }
        else
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;
        return View();
    }
}
