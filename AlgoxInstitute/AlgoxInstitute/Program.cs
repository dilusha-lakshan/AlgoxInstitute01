using Algox.Data;
using AlgoxInstitute.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
	options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 2. IDENTITY CONFIGURATION (Critical for Demo)
// We set RequireConfirmedAccount = false so you can login without email verification.
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
	options.SignIn.RequireConfirmedAccount = false;
	options.Password.RequireDigit = false;
	options.Password.RequireNonAlphanumeric = false;
	options.Password.RequireUppercase = false;
	options.Password.RequiredLength = 3;
})
	.AddRoles<IdentityRole>() // Enables Admin/Teacher/Student roles
	.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3. RUN MIGRATIONS & SEEDER
using (var scope = app.Services.CreateScope())
{
	var services = scope.ServiceProvider;
	var logger = services.GetRequiredService<ILogger<Program>>();

	try
	{
		var db = services.GetRequiredService<ApplicationDbContext>();
		// Automatically creates the database if it doesn't exist
		await db.Database.MigrateAsync();

		// Creates the 'admin@institute.com' user
		await DbSeeder.SeedRolesAndAdminAsync(services);
		logger.LogInformation("Database migration and seeding completed successfully.");
	}
	catch (Exception ex)
	{
		logger.LogError(ex, "An error occurred while migrating or seeding the database.");
	}
}

// 4. PIPELINE
if (app.Environment.IsDevelopment())
{
	app.UseMigrationsEndPoint();
}
else
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();

// IMPORTANT: Loads CSS/Images from wwwroot
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();