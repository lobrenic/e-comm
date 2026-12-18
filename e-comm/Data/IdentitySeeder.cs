using e_comm.Models;
using Microsoft.AspNetCore.Identity;

namespace e_comm.Data
{
    public static class IdentitySeeder
    {
        public const string AdminRole = "Admin";

        public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            if(!await roleManager.RoleExistsAsync(AdminRole))
                await roleManager.CreateAsync(new IdentityRole(AdminRole));

            var email = configuration["AdminSeed:Email"];
            var password=configuration["AdminSeed:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return;

            var admin = await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new ApplicationUser { UserName = email, Email = email };
                var result = await userManager.CreateAsync(admin, password);

                if (!result.Succeeded)
                {
                    return;
                }
            }
            if(!await userManager.IsInRoleAsync(admin, AdminRole))
            {
                await userManager.AddToRoleAsync(admin,AdminRole);
            }
        }
    }
}
