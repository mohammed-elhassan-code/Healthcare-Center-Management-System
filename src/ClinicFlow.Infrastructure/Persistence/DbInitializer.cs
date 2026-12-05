using Microsoft.AspNetCore.Identity;
using ClinicFlow.Infrastructure.Identity;

namespace ClinicFlow.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        // 1. إنشاء الأدوار الثلاثة إذا لم تكن موجودة
        string[] roles = [Roles.Admin, Roles.Receptionist, Roles.Doctor];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. إنشاء حساب مدير المركز الافتراضي
        var adminEmail = "admin@clinicflow.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Admin",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, Roles.Admin);
            }
        }
    }
}
