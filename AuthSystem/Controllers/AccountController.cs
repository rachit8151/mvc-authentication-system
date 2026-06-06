using AuthSystem.Data;
using AuthSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace AuthSystem.Controllers
{
	public class AccountController : Controller
	{
		private readonly AuthDbContext auth;
		public AccountController(AuthDbContext auth)
		{
			this.auth = auth;
		}
		//public IActionResult Index()
		//{
		//	return View();
		//}

		public IActionResult Register()
		{
			return View();
		}
		[HttpPost]
		public IActionResult Register(User user)
		{
			auth.Users.Add(user);
			auth.SaveChanges();
			return RedirectToAction("Login");
		}

		public IActionResult Login()
		{
			return View();
		}
		[HttpPost]
		public IActionResult Login(User user)
		{
			var checkUser = auth.Users.FirstOrDefault(u => u.Username == user.Username &&
				u.Password == user.Password
			);
			if (checkUser != null)
			{
				HttpContext.Session.SetString("Username", checkUser.Username);
				return RedirectToAction("UserDashboard", "Home");
			}
			TempData["ErrorLogin"] = "Invalid Username or Password";
			return View();
		}

		public IActionResult Logout()
		{
			HttpContext.Session.Clear();
			return RedirectToAction("Login");
		}
	}
}
