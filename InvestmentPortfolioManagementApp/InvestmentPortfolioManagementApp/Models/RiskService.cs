using InvestmentPortfolioApp.Data;

namespace InvestmentPortfolioApp.Models
{
    public class RiskService : IRiskService
    {
        private readonly InvestmentDbContext context;
        private readonly IReportService reportService;

        public RiskService(InvestmentDbContext context, IReportService reportService)
        {
            this.context = context;
            this.reportService = reportService;
        }

        public Risk CalculateRisk(int portfolioId)
        {
            var assets = context.Assets.Where(a => a.PortfolioId == portfolioId).ToList();

            if (assets == null || assets.Count == 0)
                throw new InvalidOperationException("No assets found for the portfolio.");

            var riskWeights = new Dictionary<AssetType, int>
    {
        { AssetType.Stock, 3 },
        { AssetType.Bond, 1 },
        { AssetType.MutualFund, 2 }
    };

            int totalScore = assets.Sum(a => a.Quantity * riskWeights[a.AssetType]);
            int totalQuantity = assets.Sum(a => a.Quantity);
            double averageRiskScore = (double)totalScore / totalQuantity;

            RiskLevel riskLevel;
            if (averageRiskScore >= 2.5)
                riskLevel = RiskLevel.High;
            else if (averageRiskScore >= 1.5)
                riskLevel = RiskLevel.Medium;
            else
                riskLevel = RiskLevel.Low;

            var risk = new Risk
            {
                PortfolioId = portfolioId,
                RiskLevel = riskLevel,
                AnalysisDate = DateTime.Now
            };

            context.Risks.Add(risk);
            context.SaveChanges();

            return risk;
        }


        public Risk ViewRisk(int pId)
        {
            reportService.GenerateRiskReport(pId);
            return context.Risks.Where(r => r.PortfolioId == pId)
                .OrderByDescending(r => r.AnalysisDate)
                .FirstOrDefault();
        }
    }
}
