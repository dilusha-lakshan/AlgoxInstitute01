using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AlgoxInstitute.Controllers
{
	[Authorize(Roles = "Admin,Teacher")] // Only teachers/admins can see reports
	public class ReportsController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}