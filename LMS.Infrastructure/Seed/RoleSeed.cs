using LMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.Infrastructure.Seed
{
    public static class RoleSeed
    {
        public static async Task SeedAsync(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole<int>> roleManager,
            AppDbContext context)
        {
          
            // 1️⃣ إنشاء الأدوار الأساسية لو مش موجودة
            string[] roles = { "Admin", "Instructor", "Student" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<int>(role));
                }
            }

            // 2️⃣ إنشاء المستخدمين الأساسيين
            var admin = await CreateUserIfNotExists(userManager, "Ahmed1@gmail.com", "P@ssw0rd!", "Admin", "System Admin");
            var instructor = await CreateUserIfNotExists(userManager, "Ahmed2@gmail.com", "P@ssw0rd!", "Instructor", "Demo Instructor");
            var student = await CreateUserIfNotExists(userManager, "Ahmed3@gmail.com", "P@ssw0rd!", "Student", "Demo Student");

            // 3️⃣ إضافة بيانات تجريبية للكورسات
            if (!await context.Courses.AnyAsync())
            {
                var course1 = new Course
                {
                    Title = "Introduction to Programming",
                    Description = "Basics of programming with C#",
                    InstructorId = instructor.Id
                };

                var course2 = new Course
                {
                    Title = "Advanced Databases",
                    Description = "Learn SQL, indexing, and query optimization",
                    InstructorId = instructor.Id
                };

                context.Courses.AddRange(course1, course2);
                await context.SaveChangesAsync();

                // 4️⃣ تسجيل الطالب في الكورس الأول
                context.Enrollments.Add(new Enrollment
                {
                    CourseId = course1.Id,
                    StudentId = student.Id
                });

                await context.SaveChangesAsync();
            }
        }

        private static async Task<AppUser> CreateUserIfNotExists(
            UserManager<AppUser> userManager,
            string email,
            string password,
            string role,
            string fullName)
        {
            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser == null)
            {
                var user = new AppUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName
                };

                var result = await userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                    return user;
                }
                else
                {
                    throw new Exception($"Failed to create {role} user: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }

            return existingUser;
        }
    }
}
