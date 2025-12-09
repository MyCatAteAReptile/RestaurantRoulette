using Microsoft.AspNetCore.Identity;
using RestaurantRoulette.Models;

namespace RestaurantRoulette.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var adminLogin = "admin";
            var admin = await userManager.FindByNameAsync(adminLogin);
            if (admin == null)
            {
                admin = new ApplicationUser { UserName = adminLogin };

                var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");
                if (string.IsNullOrWhiteSpace(adminPassword))
                    throw new InvalidOperationException("ADMIN_PASSWORD environment variable is not set or empty.");

                var createResult = await userManager.CreateAsync(admin, adminPassword);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create admin user: {errors}");
                }

                var addToRoleResult = await userManager.AddToRoleAsync(admin, "Admin");
                if (!addToRoleResult.Succeeded)
                {
                    var errors = string.Join("; ", addToRoleResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to assign admin role: {errors}");
                }
            }
        }
    }

}
