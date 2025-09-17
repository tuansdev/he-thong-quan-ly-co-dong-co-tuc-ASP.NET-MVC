namespace ShareholderManagement.Models.ViewModels
{
    public class DashboardViewModel
    {
        public DashboardStats Stats { get; set; }
        public ChartData ShareOwnershipChart { get; set; }
        public ChartData DividendTrendChart { get; set; }
        public List<Dividend> RecentDividends { get; set; } = new List<Dividend>();
        public List<TransactionDisplayItem> RecentTransactions { get; set; } = new List<TransactionDisplayItem>();
    }

    public class DashboardStats
    {
        public int TotalShareholders { get; set; }
        public int TotalShares { get; set; }
        public decimal TotalDividendThisYear { get; set; }
        public int PendingDividendPayments { get; set; }
    }

    public class ChartData
    {
        public string Title { get; set; }
        public List<string> Labels { get; set; } = new List<string>();
        public List<decimal> Data { get; set; } = new List<decimal>();
        public List<string> BackgroundColors { get; set; } = new List<string>();
    }

    public class TransactionDisplayItem
    {
        public DateTime TransactionDate { get; set; }
        public string DisplayText { get; set; }
        public int Quantity { get; set; }
        public TransactionType Type { get; set; }
        public string FromShareholderName { get; set; }
        public string ToShareholderName { get; set; }
        public string Note { get; set; }
    }
}
