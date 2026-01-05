using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlgoxInstitute.Controllers
{
	[Authorize(Roles = "Admin")] // Only Admins can access this controller
	public class AdminController : Controller
	{
		private readonly UserManager<IdentityUser> _userManager;

		public AdminController(UserManager<IdentityUser> userManager)
		{
			_userManager = userManager;
		}

		// --- 1. LIST ALL USERS ---
		public async Task<IActionResult> Users()
		{
			var users = await _userManager.Users.ToListAsync();
			return View(users);
		}

		// --- 2. DELETE USER ---
		[HttpPost]
		public async Task<IActionResult> DeleteUser(string id)
		{
			var user = await _userManager.FindByIdAsync(id);

			if (user != null)
			{
				// Prevent deleting yourself!
				if (User.Identity.Name == user.Email)
				{
					TempData["Error"] = "You cannot delete your own admin account!";
					return RedirectToAction("Users");
				}

				await _userManager.DeleteAsync(user);
				TempData["Message"] = "User deleted successfully.";
			}
			else
			{
				TempData["Error"] = "User not found.";
			}

			return RedirectToAction("Users");
		}

		// --- 3. CREATE USER (From previous step) ---
		public IActionResult CreateUser()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> CreateUser(string email, string password, string role)
		{
			var userExists = await _userManager.FindByEmailAsync(email);
			if (userExists != null)
			{
				ViewBag.Message = "User already exists!";
				return View();
			}

			var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
			var result = await _userManager.CreateAsync(user, password);

			if (result.Succeeded)
			{
				await _userManager.AddToRoleAsync(user, role);
				ViewBag.Message = $"User {email} created as {role}!";
			}
			else
			{
				ViewBag.Message = "Error: " + string.Join(", ", result.Errors.Select(e => e.Description));
			}

			return View();
		}
	}
}