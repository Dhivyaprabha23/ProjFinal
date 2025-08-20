namespace InvestmentPortfolioApp.Models
{
    public interface IAssetService
    {
        Asset AddAssetToPortfolio(int pId, Asset asset);

        List<Asset> GetAssetsByPortfolioId(int portfolioId);
    }
}
