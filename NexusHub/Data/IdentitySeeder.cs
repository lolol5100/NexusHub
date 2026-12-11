using Microsoft.AspNetCore.Identity;

namespace NexusHub.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        string adminPassword)
    {
       
        var roleManager = services
            .GetRequiredService<RoleManager<IdentityRole>>();

       
        var userManager = services
            .GetRequiredService<UserManager<ApplicationUser>>();


        string[] roles = ["Staff", "User"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                EnsureSuccess(result);
            }
        }

        const string adminEmail = "staff@localhost.com";

        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin == null)      
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(
                admin, adminPassword);

            EnsureSuccess(result);
        }

        if (!await userManager.IsInRoleAsync(
            admin, "Staff"))
        {
            var result = await userManager.AddToRoleAsync(
                admin, "Staff");

            EnsureSuccess(result);
        }
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ",
                result.Errors.Select(e => e.Description)));
        }
    }
}