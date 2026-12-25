
namespace PortfolioAnalyzer
{
    public class Transaction
    {
        public DateTime Date { get; set; } // REQUIRED
        public string Action { get; set; } = string.Empty; // default empty
        public string? Symbol { get; set; } // question mark = can be null
        public string? Description { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal FeesAndComm { get; set; } // defaults to 0, required
        public decimal Amount { get; set; } // defaults to 0, required
    }

    public class PositionSummary
    {
        public string Symbol { get; set; } = string.Empty; // The stock or ETF ticker (e.g., NVDA, O, SWPPX).
        public decimal TotalShares { get; set; } // Net number of shares held after buys, reinvests, and sells.
        public decimal TotalCostBasis { get; set; } // Total dollars spent buying those shares (adjusted down when you sell).
        public decimal TotalDividendsReceived { get; set; } // Total cash and reinvested dividends paid by this ticker.
        public decimal AverageCostPerShare { get; set; } // Average price paid per share (TotalCostBasis / TotalShares).
        public decimal DividendReturnPercentage { get; set; } // Dividends earned as a percentage of what you put in (TotalDividendsReceived / TotalCostBasis * 100).
    }

}