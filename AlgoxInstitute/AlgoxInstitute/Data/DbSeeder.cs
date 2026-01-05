using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using AlgoxInstitute.Models;
using AlgoxInstitute.Data;

namespace Algox.Data
{
	public static class DbSeeder
	{
		public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
		{
			// 1. Get Services
			var userManager = service.GetRequiredService<UserManager<IdentityUser>>();
			var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();
			var context = service.GetRequiredService<ApplicationDbContext>();

			// 2. Create Roles
			string[] roleNames = { "Admin", "Teacher", "Student" };
			foreach (var roleName in roleNames)
			{
				if (!await roleManager.RoleExistsAsync(roleName))
				{
					await roleManager.CreateAsync(new IdentityRole(roleName));
				}
			}

			// 3. Create Users
			// -- Admin --
			if (await userManager.FindByEmailAsync("admin@institute.com") == null)
			{
				var admin = new IdentityUser { UserName = "admin@institute.com", Email = "admin@institute.com", EmailConfirmed = true };
				await userManager.CreateAsync(admin, "Admin@123");
				await userManager.AddToRoleAsync(admin, "Admin");
			}

			// -- Teacher --
			string teacherEmail = "teacher@institute.com";
			if (await userManager.FindByEmailAsync(teacherEmail) == null)
			{
				var teacher = new IdentityUser { UserName = teacherEmail, Email = teacherEmail, EmailConfirmed = true };
				await userManager.CreateAsync(teacher, "Teacher@123");
				await userManager.AddToRoleAsync(teacher, "Teacher");
			}

			// -- Student --
			if (await userManager.FindByEmailAsync("student@demo.com") == null)
			{
				var student = new IdentityUser { UserName = "student@demo.com", Email = "student@demo.com", EmailConfirmed = true };
				await userManager.CreateAsync(student, "Student@123");
				await userManager.AddToRoleAsync(student, "Student");
			}

			// 4. Create IT Courses (If none exist)
			if (!context.Courses.Any())
			{
				var courses = new List<Course>
				{
					new Course
					{
						Title = "Introduction to Software Engineering",
						Description = "Learn the fundamentals of SDLC, Agile methodology, and coding best practices.",
						TeacherEmail = teacherEmail,
						PdfUrl = "" // Empty for now
                    },
					new Course
					{
						Title = "Full Stack Web Development",
						Description = "Master HTML, CSS, JavaScript, and ASP.NET Core MVC for building modern web apps.",
						TeacherEmail = teacherEmail,
						PdfUrl = ""
					},
					new Course
					{
						Title = "Cybersecurity Essentials",
						Description = "Protect systems and networks from digital attacks. Perfect for beginners.",
						TeacherEmail = teacherEmail,
						PdfUrl = ""
					},
					new Course
					{
						Title = "Data Science with Python",
						Description = "Analyze data and build machine learning models using Python and Pandas.",
						TeacherEmail = teacherEmail,
						PdfUrl = ""
					}
				};

				context.Courses.AddRange(courses);
				await context.SaveChangesAsync();
			}
		}
	}
}