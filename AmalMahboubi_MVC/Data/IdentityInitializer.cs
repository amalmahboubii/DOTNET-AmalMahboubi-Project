using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace AmalMahboubi_MVC.Data;

// Initialisation locale explicite : aucun mot de passe en dur dans le projet.
public static class IdentityInitializer
{
    public static async Task<int> CreateAdminAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roles.RoleExistsAsync(role))
            {
                var result = await roles.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded) return ShowErrors(result);
            }
        }

        var admins = await users.GetUsersInRoleAsync("Admin");
        if (admins.Count > 0)
        {
            Console.WriteLine("Administrateur déjà configuré : " + admins[0].Email);
            return 0;
        }

        Console.Write("Email du premier administrateur : ");
        var email = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(email))
        {
            Console.Error.WriteLine("Email obligatoire.");
            return 1;
        }

        // Ne transforme pas silencieusement un compte existant en administrateur.
        if (await users.FindByEmailAsync(email) is not null)
        {
            Console.Error.WriteLine("Cet email existe déjà. Choisissez un autre email.");
            return 1;
        }

        Console.Write("Mot de passe (8 caractères minimum, majuscule, minuscule, chiffre, symbole) : ");
        var password = ReadPassword();
        Console.WriteLine();
        if (string.IsNullOrEmpty(password)) return 1;

        var admin = new IdentityUser { UserName = email, Email = email };
        var creation = await users.CreateAsync(admin, password);
        if (!creation.Succeeded) return ShowErrors(creation);

        var assignment = await users.AddToRoleAsync(admin, "Admin");
        if (!assignment.Succeeded)
        {
            await users.DeleteAsync(admin);
            return ShowErrors(assignment);
        }

        Console.WriteLine("Compte Admin créé. Vous pouvez maintenant vous connecter.");
        return 0;
    }

    private static string ReadPassword()
    {
        if (Console.IsInputRedirected)
            throw new InvalidOperationException("Lancez cette commande dans un terminal interactif.");

        var result = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) return result.ToString();
            if (key.Key == ConsoleKey.Backspace)
            {
                if (result.Length > 0) result.Length--;
            }
            else if (!char.IsControl(key.KeyChar)) result.Append(key.KeyChar);
        }
    }

    private static int ShowErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
            Console.Error.WriteLine(error.Description);
        return 1;
    }
}
