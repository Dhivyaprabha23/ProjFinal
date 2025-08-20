using InvestmentPortfolioApp.Data;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPortfolioApp.Models
{
    public class AssetService : IAssetService
    {
        private readonly InvestmentDbContext context;
        private readonly IReportService reportService;
        public AssetService(InvestmentDbContext context, IReportService reportService)
        {
            this.context = context;
            this.reportService = reportService;
        }
        public Asset AddAssetToPortfolio(int pId, Asset asset)
        {
            var portfolio = context.Portfolios.Find(pId);
            if (portfolio == null)
            {
                throw new Exception("Portfolio not found");
            }

            asset.PortfolioId = pId;
            context.Assets.Add(asset);
            int result = context.SaveChanges();

            Console.WriteLine($"Asset saved with result: {result}"); // Should be > 0
            return asset;
        }


        public List<Asset> GetAssetsByPortfolioId(int portfolioId)
        {
            reportService.GenerateAssetReport(portfolioId);
            return context.Assets
                .Where(a => a.PortfolioId == portfolioId).Include(a => a.Portfolio)
                .ToList();
        }
    }
}
