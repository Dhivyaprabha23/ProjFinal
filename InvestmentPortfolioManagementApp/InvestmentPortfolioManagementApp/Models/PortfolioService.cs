using InvestmentPortfolioApp.Data;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPortfolioApp.Models
{
    public class PortfolioService : IPortfolioService
    {
        private readonly InvestmentDbContext context;
        private readonly IReportService reportService;

        public PortfolioService(InvestmentDbContext context, IReportService reportService)
        {
            this.context = context;
            this.reportService = reportService;
        }

        // Create a new portfolio

        public Portfolio CreatePortfolio(Portfolio portfolio)
        {
            context.Portfolios.Add(portfolio);
            context.SaveChanges();
            return portfolio;
        }




        
        public List<Portfolio> ViewPortfolioDetails(int userId)
        {
            var portfolios = context.Portfolios
                .Include(p => p.Assets)
                .Where(p => p.UserId == userId)
                .ToList();

            foreach (var portfolio in portfolios)
            {
                reportService.GeneratePortfolioReport(portfolio.PortfolioId);
            }

            return portfolios;
        }

        
    }
}
