using Microsoft.AspNetCore.Identity;

namespace PrimeVideoApp.Data;

public static class Roles
{
    public const string Administrador = "Administrador";
    public const string Consulta = "Consulta";
}

public static class Seed
{
    public static async Task InicializarAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var config = services.GetRequiredService<IConfiguration>();

        foreach (var rol in new[] { Roles.Administrador, Roles.Consulta })
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));

        var email = config["Seed:AdminEmail"];
        var pass = config["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pass)) return;

        var admin = await userManager.FindByEmailAsync(email);
        if (admin == null)
        {
            admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var r = await userManager.CreateAsync(admin, pass);
            if (!r.Succeeded) return;
        }
        if (!await userManager.IsInRoleAsync(admin, Roles.Administrador))
            await userManager.AddToRoleAsync(admin, Roles.Administrador);
    }
}
