namespace InvestmentPortfolioApp.Models
{
    public interface IPerformanceService
    {
        Performance GetAssetPerformance(int assetId);
        List<Performance> GetPortfolioPerformance(int pId);
    }
}
