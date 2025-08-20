using InvestmentPortfolioApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPortfolioApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUserService userService;
        private readonly IReportService reportService;

        public AdminController(IUserService userService, IReportService reportService)
        {
            this.userService = userService;
            this.reportService = reportService;
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            ViewBag.Username = TempData["Username"];
            return View();
        }

        [HttpGet]
        public IActionResult ManageUsers()
        {
            var users = new List<User>(); // Replace with actual user fetching logic
            return View(users);
        }

        [HttpGet]
        public IActionResult Reports(int portfolioId)
        {
            var reports = reportService.GenerateAnalysisReport(portfolioId, ReportType.Portfolio);
            return View(reports);
        }
    }
}
