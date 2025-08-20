using InvestmentPortfolioApp.Data;
using System.Text.Json;

namespace InvestmentPortfolioApp.Models
{
    public class PerformanceService : IPerformanceService
    {
        private readonly InvestmentDbContext context;
        private readonly HttpClient httpClient;
        private readonly string _apiKey = "ERZMAHXKJUTT3MCV";

        public PerformanceService(InvestmentDbContext context)
        {
            this.context = context;
            this.httpClient = new HttpClient();
        }

        public Performance GetAssetPerformance(int assetId)
        {
            var asset = context.Assets.Find(assetId);
            if (asset == null)
                throw new Exception("Asset not found");

            decimal latestPrice;

            switch (asset.AssetType)
            {
                case AssetType.Stock:
                case AssetType.MutualFund:
                    latestPrice = GetLatestMarketPrice(asset.AssetName).Result; // Using AssetName as symbol
                    break;

                case AssetType.Bond:
                    latestPrice = asset.PurchasePrice; // Bonds are static
                    break;

                default:
                    throw new Exception("Unsupported asset type");
            }

            var currentValue = latestPrice * asset.Quantity;
            var profitLoss = (latestPrice - asset.PurchasePrice) * asset.Quantity;

            return new Performance
            {
                AssetId = asset.AssetId,
                Asset = asset, // ✅ This is essential
                CurrentValue = currentValue,
                ProfitLoss = profitLoss,
                LastUpdatedDate = DateTime.Now // Optional but useful
            };

        }

        public List<Performance> GetPortfolioPerformance(int pId)
        {
            var assets = context.Assets
                .Where(a => a.PortfolioId == pId)
                .ToList();

            var performances = new List<Performance>();

            foreach (var asset in assets)
            {
                decimal latestPrice;

                switch (asset.AssetType)
                {
                    case AssetType.Stock:
                    case AssetType.MutualFund:
                        latestPrice = GetLatestMarketPrice(asset.AssetName).Result;
                        break;

                    case AssetType.Bond:
                        latestPrice = asset.PurchasePrice;
                        break;

                    default:
                        throw new Exception("Unsupported asset type");
                }

                var currentValue = latestPrice * asset.Quantity;
                var profitLoss = (latestPrice - asset.PurchasePrice) * asset.Quantity;

                performances.Add(new Performance
                {
                    AssetId = asset.AssetId,
                    CurrentValue = currentValue,
                    ProfitLoss = profitLoss
                });
            }

            return performances;
        }


        private async Task<decimal> GetLatestMarketPrice(string symbol)
        {
            var url = $"https://www.alphavantage.co/query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={_apiKey}";
            var response = await httpClient.GetStringAsync(url);

            var json = JsonDocument.Parse(response);

            if (json.RootElement.TryGetProperty("Global Quote", out var quote) &&
                quote.TryGetProperty("05. price", out var priceElement))
            {
                var priceString = priceElement.GetString();
                if (decimal.TryParse(priceString, out var price))
                {
                    return price;
                }
            }

            Console.WriteLine($"Price data not found or invalid for symbol: {symbol}");
            return 0m; // or throw a custom exception, or skip asset
        }

    }
}
