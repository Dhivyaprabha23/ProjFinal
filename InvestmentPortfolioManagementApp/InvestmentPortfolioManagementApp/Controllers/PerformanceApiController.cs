using InvestmentPortfolioApp.Models;
using InvestmentPortfolioApp.Data;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPortfolioApp.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceApiController : ControllerBase
    {
        private readonly IPerformanceService _performanceService;
        private readonly InvestmentDbContext _context;

        public PerformanceApiController(IPerformanceService performanceService, InvestmentDbContext context)
        {
            _performanceService = performanceService;
            _context = context;
        }

        [HttpGet("asset/{id}")]
        public IActionResult GetAssetPerformance(int id)
        {
            try
            {
                var result = _performanceService.GetAssetPerformance(id);

                if (result == null || result.Asset == null)
                {
                    return NotFound(new { error = "Asset not found or no performance data available." });
                }

                var response = new
                {
                    asset = new
                    {
                        assetName = result.Asset.AssetName,
                        assetType = result.Asset.AssetType,
                        quantity = result.Asset.Quantity,
                        purchasePrice = result.Asset.PurchasePrice
                    },
                    currentValue = result.CurrentValue,
                    profitLoss = result.ProfitLoss,
                    lastUpdatedDate = result.LastUpdatedDate
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while retrieving asset performance.", details = ex.Message });
            }
        }

        [HttpGet("portfolio/{id}")]
        public IActionResult GetPortfolioPerformance(int id)
        {
            try
            {
                var list = _performanceService.GetPortfolioPerformance(id);

                if (list == null || !list.Any())
                    return NotFound(new { message = $"No performance data found for portfolio ID {id}" });

                var projectedList = list.Select(perf =>
                {
                    var asset = _context.Assets.Find(perf.AssetId);
                    return new
                    {
                        AssetName = asset.AssetName,
                        Type = asset.AssetType.ToString(),
                        Quantity = asset.Quantity,
                        PurchasePrice = asset.PurchasePrice,
                        CurrentValue = perf.CurrentValue,
                        ProfitLoss = perf.ProfitLoss,
                        LastUpdatedDate = DateTime.Now
                    };
                });

                return Ok(projectedList);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
