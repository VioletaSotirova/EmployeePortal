using EmployeePortal.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace EmployeePortal.Data.Seed
{
    public class IdentitySeed
    {
        public static async Task SeedAsync(
           UserManager<ApplicationUser> userManager,
           RoleManager<IdentityRole> roleManager)
        {
            
            var roles = new[] { "Employee", "HR", "Admin" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

   
            string adminEmail = "admin@admin.com";
            string adminPassword = "Admin@12345";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "Admin",
                    HireDate = DateTime.UtcNow,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }
    }
}
