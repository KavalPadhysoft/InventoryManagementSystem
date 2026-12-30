
using Microsoft.AspNetCore.Identity;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var userManager =
                services.GetRequiredService<UserManager<ApplicationUser>>();

            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            var configuration =
                services.GetRequiredService<IConfiguration>();

            string email = configuration["AdminAccount:Email"]
                ?? throw new InvalidOperationException(
                    "Admin email is not configured.");

            string password = configuration["AdminAccount:Password"]
                ?? throw new InvalidOperationException(
                    "Admin password is not configured.");

            // Create Admin role if it does not exist
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                var roleResult = await roleManager.CreateAsync(
                    new IdentityRole("Admin"));

                if (!roleResult.Succeeded)
                {
                    throw new Exception(
                        string.Join(", ",
                            roleResult.Errors.Select(x => x.Description)));
                }
            }

            // Find existing Admin account
            var adminUser = await userManager.FindByEmailAsync(email);

            // Create Admin account if it does not exist
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = "System Administrator",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    adminUser, password);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        string.Join(", ",
                            result.Errors.Select(x => x.Description)));
                }
            }

            // Assign Admin role
            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                var result = await userManager.AddToRoleAsync(
                    adminUser, "Admin");

                if (!result.Succeeded)
                {
                    throw new Exception(
                        string.Join(", ",
                            result.Errors.Select(x => x.Description)));
                }
            }
        }
    }
}
