namespace InvestmentPortfolioApp.Models
{
    public interface IPortfolioService
    {
        Portfolio CreatePortfolio(Portfolio portfolio);
        List<Portfolio> ViewPortfolioDetails(int userId);



    }
}
