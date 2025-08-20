using InvestmentPortfolioApp.Data;
using InvestmentPortfolioApp.Models;
using InvestmentPortfolioManagementApp.Filters;
using InvestmentPortfolioManagementApp.Migrations;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPortfolioApp.Controllers
{
    public class InvestorController : Controller
    {
        private readonly IPortfolioService portfolioService;
        private readonly IAssetService assetService;
        private readonly IUserService userService;
        private readonly IRiskService riskService;
        private readonly IPerformanceService performanceService;
        private readonly InvestmentDbContext context;

        public InvestorController(
            IPortfolioService portfolioService,
            IAssetService assetService,
            IRiskService riskService,
            IUserService userService,
            IPerformanceService performanceService, InvestmentDbContext context)
        {
            this.portfolioService = portfolioService;
            this.assetService = assetService;
            this.riskService = riskService;
            this.performanceService = performanceService;
            this.userService = userService;
            this.context = context;
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            ViewBag.Username = TempData["Username"];
            return View();
        }


        [HttpGet]
        public IActionResult EditProfile()
        {
            int? userId = TempData["UserId"] as int?;
            if (userId == null)
                return RedirectToAction("Login","Home");

            var user = (new UserService(context)).GetUserById((int)userId);
            return View(user);
        }


        [HttpPost]
        public IActionResult EditProfile(User updatedUser)
        {
            //if (ModelState.IsValid)
            //{
                var user = userService.UpdateUserProfile(updatedUser);
                if (user != null)
                {
                    TempData["SuccessMessage"] = "Profile updated successfully!";
                    return RedirectToAction("Dashboard", "Investor");
                }
                else
                {
                    ModelState.AddModelError("", "User not found.");
                return View("Error");
                }
            //}//
           // return View(updatedUser);
        }







        [HttpGet]
        [AuthorizeAdminFilter]
        public IActionResult CreatePortfolio()
        {
            return View(new Portfolio());
        }

        [HttpPost]
public IActionResult CreatePortfolio(Portfolio portfolio)
{
    // Remove validation for navigation properties
    ModelState.Remove("User");

    if (!ModelState.IsValid)
        return View(portfolio);

    portfolio.UserId = Convert.ToInt32(TempData["UserId"]);
    portfolio.CreationDate = DateTime.Now;

    portfolioService.CreatePortfolio(portfolio);
    return RedirectToAction("Dashboard");
}




        [HttpGet]
        public IActionResult ViewPortfolio()
        {
            if (TempData["UserId"] == null)
            {
                ViewBag.Error = "User session expired. Please log in again.";
                return View(new List<Portfolio>()); // Pass empty list to avoid null
            }

            int userId = Convert.ToInt32(TempData["UserId"]);
            var portfolios = portfolioService.ViewPortfolioDetails(userId);

            if (portfolios == null || portfolios.Count == 0)
            {
                ViewBag.Error = "No portfolios found.";
                return View(new List<Portfolio>()); // Pass empty list to avoid null
            }

            ViewBag.ReportGenerated = true;
            return View(portfolios); // This will go to ViewPortfolio.cshtml
        }







        [HttpGet]
        
        public IActionResult AddAsset()
        {
            // Return an empty Asset model to the view
            return View(new Asset());
        }


        [HttpPost]
        public IActionResult AddAsset(Asset asset)
        {
            // Remove navigation property from validation
            ModelState.Remove("Portfolio");

            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
                return View(asset);
            }

            assetService.AddAssetToPortfolio(asset.PortfolioId, asset);
            TempData["SuccessMessage"] = "Asset added successfully!";
            return RedirectToAction("Dashboard");
        }



        [HttpGet]
        
        public IActionResult CalculateRisk()
        {
            return View(); // Shows the form to enter Portfolio ID
        }

        [HttpPost]
        public IActionResult CalculateRisk(int portfolioId)
        {
            try
            {
                var risk = riskService.CalculateRisk(portfolioId);
                TempData["SuccessMessage"] = "Risk calculated successfully.";
                return RedirectToAction("ViewRiskAnalysis", new { portfolioId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("CalculateRisk");
            }
        }

        [HttpGet]
        public IActionResult ViewRiskAnalysis(int portfolioId)
        {
            var risk = riskService.ViewRisk(portfolioId);
            if (risk == null)
            {
                ViewBag.Message = "No risk analysis available for this portfolio.";
                return View();
            }

            return View(risk);
        }




        [HttpGet]
        public IActionResult ViewPortfolioPerformance(int portfolioId)
        {
            ViewBag.PortfolioId = portfolioId;
            return View();
        }


        [HttpGet]
        public IActionResult ViewAssetPerformance(int assetId)
        {
            ViewBag.AssetId = assetId;
            return View();
        }

    }
}
