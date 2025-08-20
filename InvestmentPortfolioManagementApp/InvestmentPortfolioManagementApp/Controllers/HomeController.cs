using InvestmentPortfolioApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPortfolioApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUserService userService;

        public HomeController(IUserService userService)
        {
            this.userService = userService;
        }

        // Optional: Redirect /Home/Index to /Home/Login
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            ViewBag.Message = TempData["Message"];
            return View(new User());
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            var loggedInUser = userService.LoginUser(user);
            if (loggedInUser == null)
            {
                ViewBag.Message = "Login failed. Please check your username, password, and selected role.";
                return View(user);
            }

            // Store user info in TempData and Session
            TempData["UserId"] = loggedInUser.UserId;
            TempData["Username"] = loggedInUser.UserName;

            HttpContext.Session.SetInt32("UserId", loggedInUser.UserId); // Add this for consistency
            HttpContext.Session.SetString("Username", loggedInUser.UserName);

            return loggedInUser.Role == Role.Admin
                ? RedirectToAction("Dashboard", "Admin")
                : RedirectToAction("Dashboard", "Investor");
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View(new User());
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            bool success = userService.RegisterUser(user);
            if (!success)
            {
                ViewBag.Message = "Username already exists.";
                return View(user);
            }

            TempData["Message"] = "Registration successful. Please login.";
            return RedirectToAction("Login");
        }

       


        [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
