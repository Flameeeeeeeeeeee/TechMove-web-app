using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace TechMoveWebApp.Data
{
    public static class AdminSeeder
    {
        public static async Task SeedAdminUserAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            var adminUser = await userManager.FindByEmailAsync("admin@techmove.com");
            if (adminUser == null)
            {
                var newAdmin = new IdentityUser
                {
                    UserName = "admin@techmove.com",
                    Email = "admin@techmove.com",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(newAdmin, "AdminPassword123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }
        }
    }
}