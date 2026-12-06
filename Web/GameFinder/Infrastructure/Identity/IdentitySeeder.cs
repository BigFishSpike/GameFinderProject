namespace GameFinder.Infrastructure.Identity
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Configuration;
    using static GameFinder.Common.Constants.Roles;

    public static class IdentitySeeder
    {
        public static async Task SeedRolesAndAdminAsync(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager, IConfiguration configuration)
        {

            string[] roles =
            {
                DefaultUser,
                Administrator
            };

            foreach (string role in roles)
            {
                bool roleExists = await roleManager.RoleExistsAsync(role);

                if (!roleExists)
                {
                    IdentityResult result = await roleManager.CreateAsync(new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        string errors = string.Join("; ", result.Errors.Select(e => e.Description));

                        throw new InvalidOperationException($"Failed to create the role '{role}'. Errors: {errors}");
                    }
                }
            }

            string? adminEmail = configuration["AdminSettings:Email"];

            if (string.IsNullOrWhiteSpace(adminEmail))
            {
                return;
            }

            IdentityUser? adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                return;
            }

            bool isAdmin = await userManager.IsInRoleAsync(adminUser, Administrator);

            if (!isAdmin)
            {
                IdentityResult result = await userManager.AddToRoleAsync(adminUser, Administrator);

                if (!result.Succeeded)
                {
                    string errors = string.Join("; ", result.Errors.Select(e => e.Description));

                    throw new InvalidOperationException($"Failed to assign the Administrator role. Errors: {errors}");
                }

            }
        }

        public static async Task SeedDemoUsersAsync(UserManager<IdentityUser> userManager)
        {
            await SeedDemoUserAsync(userManager,"demoPlayer", "demo.player@example.com", "DemoPlayer123!", DefaultUser);

            await SeedDemoUserAsync(userManager, "demoCollector", "demo.collector@example.com", "DemoCollector123!", DefaultUser);

            await SeedDemoUserAsync(userManager, "demoAdmin", "demo.admin@example.com", "DemoAdmin123!", Administrator);
        }

        private static async Task SeedDemoUserAsync(UserManager<IdentityUser> userManager, string username, string email, string password, string role)
        {
            IdentityUser? user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new IdentityUser
                {
                    UserName = username,
                    Email = email,
                    EmailConfirmed = true
                };

                IdentityResult createResult = await userManager.CreateAsync(user, password);

                if (!createResult.Succeeded)
                {
                    string errors = string.Join("; ", createResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException($"Failed to create demo user '{username}'. Errors: {errors}");
                }
            }

            bool isInRole = await userManager.IsInRoleAsync(user, role);

            if (!isInRole)
            {
                IdentityResult roleResult = await userManager.AddToRoleAsync(user, role);

                if (!roleResult.Succeeded)
                {
                    string errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException($"Failed to assign role '{role}' to demo user '{username}'. Errors: {errors}");
                }
            }
        }
    }
}