using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using SSD_Lab1.Models;

namespace SSD_Lab1.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndUsers(IServiceProvider services, IConfiguration config)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            // Ensure roles
            await EnsureRole(roleManager, "Supervisor");
            await EnsureRole(roleManager, "Employee");

            // Config-driven (safe defaults for dev)
            var supervisorEmail = config["Seed:SupervisorEmail"] ?? "supervisor@lab.local";
            var supervisorPass = config["Seed:SupervisorPassword"] ?? "DevPassword!1";
            var employeeEmail = config["Seed:EmployeeEmail"] ?? "employee@lab.local";
            var employeePass = config["Seed:EmployeePassword"] ?? "DevPassword!1";

            // Users
            await EnsureUser(userManager, supervisorEmail, supervisorPass, "Super", "Visor", "Hamilton", "Supervisor");
            await EnsureUser(userManager, employeeEmail, employeePass, "Em", "Ployee", "Hamilton", "Employee");
        }

        private static async Task EnsureRole(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new IdentityRole(roleName));
        }

        private static async Task EnsureUser(UserManager<ApplicationUser> userManager,
            string email, string password, string first, string last, string city, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = first,
                    LastName = last,
                    City = city,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
