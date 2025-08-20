namespace InvestmentPortfolioApp.Models
{
    public interface IRiskService
    {
        Risk CalculateRisk(int portfolioId);
        Risk ViewRisk(int pId);
    }
}
