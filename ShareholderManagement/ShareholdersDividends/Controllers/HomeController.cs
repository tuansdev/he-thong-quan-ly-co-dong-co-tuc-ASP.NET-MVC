using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShareholderManagement.Data;
using ShareholderManagement.Models;
using ShareholderManagement.Models.ViewModels;
using ShareholdersDividends.Models;
using System.Diagnostics;

namespace ShareholdersDividends.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ShareholderDbContext _context;

        public HomeController(ILogger<HomeController> logger, ShareholderDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var currentYear = DateTime.Now.Year;

                // L?y th?ng kê c? b?n
                var totalShareholders = await _context.Shareholders.CountAsync();
                var totalShares = await _context.Shareholders
                    .Include(s => s.Shareholdings)
                    .SumAsync(s => s.Shareholdings.Sum(sh => sh.Quantity));

                // Tính t?ng c? t?c trong n?m nay
                var totalDividendThisYear = await _context.DividendPayments
                    .Include(dp => dp.Dividend)
                    .Where(dp => dp.Dividend.RecordDate.Year == currentYear)
                    .SumAsync(dp => dp.Amount);

                // ??m s? thanh toán c? t?c ?ang ch? x? lý
                var pendingDividendPayments = await _context.DividendPayments
                    .CountAsync(dp => dp.PaymentStatus == PaymentStatus.UNPAID);

                // L?y d? li?u s? h?u c? ph?n cho bi?u ??
                var shareOwnership = await _context.Shareholders
                    .Include(s => s.Shareholdings)
                    .Where(s => s.Shareholdings.Any(sh => sh.Quantity > 0))
                    .Select(s => new { s.FullName, TotalShares = s.Shareholdings.Sum(sh => sh.Quantity) })
                    .ToListAsync();

                // L?y d? li?u xu h??ng c? t?c (theo n?m)
                var dividendTrendData = await _context.Dividends
                    .GroupBy(d => d.RecordDate.Year)
                    .Select(g => new
                    {
                        Year = g.Key,
                        Total = g.Sum(d => d.DividendPayments.Sum(dp => (decimal?)dp.Amount ?? 0))
                    })
                    .OrderBy(x => x.Year)
                    .ToListAsync();

                // L?y các c? t?c g?n ?ây cùng v?i thông tin thanh toán
                var recentDividends = await _context.Dividends
                    .Include(d => d.DividendPayments)
                    .OrderByDescending(d => d.RecordDate)
                    .Take(5)
                    .ToListAsync();

                // L?y các giao d?ch g?n ?ây v?i thông tin c? ?ông
                var recentTransactionsQuery = await _context.Transactions
                    .Include(t => t.FromShareholder)
                    .Include(t => t.ToShareholder)
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(5)
                    .ToListAsync();

                var recentTransactions = recentTransactionsQuery.Select(t => new TransactionDisplayItem
                {
                    TransactionDate = t.TransactionDate,
                    Quantity = t.Quantity,
                    Type = t.Type,
                    FromShareholderName = t.FromShareholder?.FullName,
                    ToShareholderName = t.ToShareholder?.FullName,
                    Note = t.Note,
                    DisplayText = t.Type switch
                    {
                        TransactionType.BUY => $"Mua {t.Quantity:N0} c? ph?n",
                        TransactionType.SELL => $"Bán {t.Quantity:N0} c? ph?n",
                        TransactionType.TRANSFER => $"Chuy?n nh??ng {t.Quantity:N0} c? ph?n",
                        _ => $"{t.Quantity:N0} c? ph?n"
                    }
                }).ToList();

                var model = new DashboardViewModel
                {
                    Stats = new DashboardStats
                    {
                        TotalShareholders = totalShareholders,
                        TotalShares = totalShares,
                        TotalDividendThisYear = totalDividendThisYear,
                        PendingDividendPayments = pendingDividendPayments
                    },
                    ShareOwnershipChart = new ChartData
                    {
                        Title = "T? l? s? h?u c? ph?n",
                        Labels = shareOwnership.Select(s => s.FullName).ToList(),
                        Data = shareOwnership.Select(s => (decimal)s.TotalShares).ToList(),
                        BackgroundColors = GenerateColors(shareOwnership.Count)
                    },
                    DividendTrendChart = new ChartData
                    {
                        Title = "Xu h??ng c? t?c theo n?m",
                        Labels = dividendTrendData.Select(d => d.Year.ToString()).ToList(),
                        Data = dividendTrendData.Select(d => d.Total).ToList(),
                        BackgroundColors = new List<string> { "#007bff" }
                    },
                    RecentDividends = recentDividends,
                    RecentTransactions = recentTransactions
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "L?i khi t?i d? li?u b?ng ?i?u khi?n");
                TempData["ErrorMessage"] = $"L?i khi t?i d? li?u b?ng ?i?u khi?n: {ex.Message}";

                var emptyModel = new DashboardViewModel
                {
                    Stats = new DashboardStats(),
                    ShareOwnershipChart = new ChartData { Title = "T? l? s? h?u c? ph?n" },
                    DividendTrendChart = new ChartData { Title = "Xu h??ng c? t?c" },
                    RecentDividends = new List<Dividend>(),
                    RecentTransactions = new List<TransactionDisplayItem>()
                };

                return View(emptyModel);
            }
        }

        private List<string> GenerateColors(int count)
        {
            var baseColors = new List<string>
            {
                "#007bff", "#28a745", "#ffc107", "#dc3545", "#17a2b8",
                "#6f42c1", "#e83e8c", "#fd7e14", "#20c997", "#6c757d"
            };

            var colors = new List<string>();
            for (int i = 0; i < count; i++)
            {
                colors.Add(baseColors[i % baseColors.Count]);
            }

            return colors;
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}