using Microsoft.AspNetCore.Identity;
using SchoolSystem.Models;

namespace SchoolSystem.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // 1. إنشاء الأدوار إذا لم تكن موجودة
            string[] roleNames = { Roles.Admin, Roles.Teacher, Roles.Student, Roles.Parent };

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. إنشاء مستخدم المدير الافتراضي (Super Admin)
            var adminEmail = "admin@school.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "مدير النظام",
                    UserType = "Admin",
                    EmailConfirmed = true
                };

                // كلمة مرور قوية جداً
                var createPowerUser = await userManager.CreateAsync(newAdmin, "Admin@123456");

                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, Roles.Admin);
                }
            }
        }
    }
}