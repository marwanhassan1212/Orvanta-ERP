
using Microsoft.AspNetCore.Identity;
using Orvanta.Models;

namespace Orvanta.Data
{
    public static class DbInitializer
    {
        private static readonly string[] Roles =
        {
            "Admin",
            "Manager",
            "Accountant",
            "SalesEmployee",
            "WarehouseEmployee"
        };

        public static async Task InitializeAsync(
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Seed Roles

            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new Exception(
                            $"Failed to create role {role}: " +
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }

            // 2. Read Initial Admin Configuration

            var adminName = configuration["SeedAdmin:FullName"];
            var adminEmail = configuration["SeedAdmin:Email"];
            var adminPassword = configuration["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(adminName) ||
                string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Initial Admin configuration is missing.");
            }

            // 3. Check Existing Admin

            var existingUser = await userManager.FindByEmailAsync(adminEmail);

            if (existingUser != null)
            {
                return;
            }

            // 4. Create Initial Admin

            var admin = new ApplicationUser
            {
                FullName = adminName,
                UserName = adminEmail,
                Email = adminEmail,
                IsActive = true
            };

            var createResult = await userManager.CreateAsync(
                admin,
                adminPassword);

            if (!createResult.Succeeded)
            {
                throw new Exception(
                    "Failed to create initial Admin: " +
                    string.Join(", ", createResult.Errors.Select(e => e.Description)));
            }

            // 5. Assign Admin Role

            var roleResult = await userManager.AddToRoleAsync(
                admin,
                "Admin");

            if (!roleResult.Succeeded)
            {
                throw new Exception(
                    "Failed to assign Admin role: " +
                    string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}
