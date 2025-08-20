namespace InvestmentPortfolioApp.Models
{
    public interface IReportService
    {
        Report GeneratePortfolioReport(int portfolioId);
        Report GenerateRiskReport(int portfolioId);
        Report GenerateAssetReport(int portfolioId);
        List<Report> GenerateAnalysisReport(int portfolioId, ReportType type);
    }
}
