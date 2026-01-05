using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AlgoxInstitute.Controllers
{
	[Authorize]
	public class QuizzesController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}

		public IActionResult TakeExam(string id)
		{
			ViewBag.CourseName = id;
			return View();
		}

		[HttpPost]
		public IActionResult SubmitExam()
		{
			return View("Result");
		}
	}
}