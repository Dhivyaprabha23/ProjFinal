using InvestmentPortfolioApp.Data;

namespace InvestmentPortfolioApp.Models
{
    public class ReportService : IReportService
    {
        private readonly InvestmentDbContext context;

        public ReportService(InvestmentDbContext context)
        {
            this.context = context;
        }
        public Report GeneratePortfolioReport(int portfolioId)
        {
            var report = new Report
            {
                ReportType = ReportType.Portfolio,
                GeneratedDate = DateTime.Now,
                PortfolioId = portfolioId
            };

            context.Reports.Add(report);
            context.SaveChanges();
            return report;
        }

        public Report GenerateRiskReport(int portfolioId)
        {
            var report = new Report
            {
                ReportType = ReportType.Risk,
                GeneratedDate = DateTime.Now,
                PortfolioId = portfolioId
            };

            context.Reports.Add(report);
            context.SaveChanges();
            return report;
        }

        public Report GenerateAssetReport(int portfolioId)
        {
            var report = new Report
            {
                ReportType = ReportType.Asset,
                GeneratedDate = DateTime.Now,
                PortfolioId = portfolioId
            };

            context.Reports.Add(report);
            context.SaveChanges();
            return report;
        }

        public List<Report> GenerateAnalysisReport(int portfolioId, ReportType type) //Fetches all assets in portfolio
        {

            List<Report> reports = context.Reports.Where(r => r.PortfolioId == portfolioId && r.ReportType == type).ToList();
            return reports;
        }
    }
}
