using AktienMarkplatz.Models;
using Microsoft.AspNetCore.Identity;

namespace AktienMarkplatz.Classes
{
    // Legt beim Start der App die Rollen und den Admin an, falls sie noch fehlen.
    // Reihenfolge ist wichtig: erst die Rollen, dann werden sie Benutzern zugewiesen.
    public static class IdentitaetsSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
        {
            await SeedRolesAsync(services);
            await BenutzerOhneRolleZuweisenAsync(services);
            await SeedAdminAsync(services, configuration);
        }

        // Legt die Rollen "Admin" und "User" an.
        public static async Task SeedRolesAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        // Jeder Benutzer ohne Rolle bekommt die Rolle "User".
        public static async Task BenutzerOhneRolleZuweisenAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            foreach (var user in userManager.Users.ToList())
            {
                var roles = await userManager.GetRolesAsync(user);
                if (roles.Count == 0)
                {
                    await userManager.AddToRoleAsync(user, "User");
                }
            }
        }

        // Legt den Admin aus appsettings.json (AdminSettings) an und gibt ihm die Rolle "Admin".
        public static async Task SeedAdminAsync(IServiceProvider services, IConfiguration configuration)
        {
            var email = configuration["AdminSettings:Email"];
            var password = configuration["AdminSettings:InitialPassword"];
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return;
            }

            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await userManager.FindByEmailAsync(email);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, password);
                if (!result.Succeeded)
                {
                    return;
                }
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
