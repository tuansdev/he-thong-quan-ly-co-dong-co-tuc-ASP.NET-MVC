// Controllers/TransactionsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShareholderManagement.Data;
using ShareholderManagement.Models;

namespace ShareholderManagement.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly ShareholderDbContext _context;

        public TransactionsController(ShareholderDbContext context)
        {
            _context = context;
        }


        // GET: Transactions
        public async Task<IActionResult> Index(int? page, TransactionType? type, DateTime? fromDate, DateTime? toDate)
        {
            var pageSize = 10;
            var pageNumber = page ?? 1;

            var transactions = _context.Transactions
                .Include(t => t.FromShareholder)
                .Include(t => t.ToShareholder)
                .AsQueryable();

            // Lọc theo loại giao dịch
            if (type.HasValue)
            {
                transactions = transactions.Where(t => t.Type == type);
                ViewBag.FilterType = type;
            }

            // Lọc theo ngày
            if (fromDate.HasValue)
            {
                transactions = transactions.Where(t => t.TransactionDate >= fromDate);
                ViewBag.FromDate = fromDate.Value.ToString("yyyy-MM-dd");
            }

            if (toDate.HasValue)
            {
                transactions = transactions.Where(t => t.TransactionDate <= toDate);
                ViewBag.ToDate = toDate.Value.ToString("yyyy-MM-dd");
            }

            var totalItems = await transactions.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var transactionList = await transactions
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;
            ViewBag.HasPrevious = pageNumber > 1;
            ViewBag.HasNext = pageNumber < totalPages;

            // Dropdown cho filter
            ViewBag.TransactionTypes = new SelectList(Enum.GetValues(typeof(TransactionType)).Cast<TransactionType>()
                .Select(e => new { Value = (int)e, Text = GetEnumDisplayName(e) }), "Value", "Text");

            return View(transactionList);
        }

        // GET: Transactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions
                .Include(t => t.FromShareholder)
                .Include(t => t.ToShareholder)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // GET: Transactions/Create
        public IActionResult Create()
        {
            ViewBag.Shareholders = new SelectList(_context.Shareholders.OrderBy(s => s.FullName), "Id", "FullName");

            var transaction = new Transaction
            {
                TransactionDate = DateTime.Now.Date
            };

            return View(transaction);
        }

        // POST: Transactions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FromShareholderId,ToShareholderId,Quantity,TransactionDate,Type,Note")] Transaction transaction)
        {
            if (ModelState.IsValid)
            {
                // Validate theo loại giao dịch
                string validationError = await ValidateTransaction(transaction);
                if (!string.IsNullOrEmpty(validationError))
                {
                    ModelState.AddModelError("", validationError);
                    ViewBag.Shareholders = new SelectList(_context.Shareholders.OrderBy(s => s.FullName), "Id", "FullName");
                    return View(transaction);
                }

                using var dbTransaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Thêm giao dịch
                    _context.Add(transaction);
                    await _context.SaveChangesAsync();

                    // Cập nhật holdings
                    await UpdateShareholdings(transaction);

                    await dbTransaction.CommitAsync();

                    TempData["SuccessMessage"] = "Giao dịch được tạo thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await dbTransaction.RollbackAsync();
                    ModelState.AddModelError("", "Có lỗi xảy ra khi thực hiện giao dịch: " + ex.Message);
                }
            }

            ViewBag.Shareholders = new SelectList(_context.Shareholders.OrderBy(s => s.FullName), "Id", "FullName");
            return View(transaction);
        }

        // GET: Tính số cổ phần hiện tại của cổ đông (AJAX)
        [HttpGet]
        public async Task<JsonResult> GetShareholderShares(int shareholderId)
        {
            var totalShares = await _context.Shareholdings
                .Where(sh => sh.ShareholderId == shareholderId)
                .SumAsync(sh => sh.Quantity);

            // Trừ đi các giao dịch bán
            var soldShares = await _context.Transactions
                .Where(t => t.FromShareholderId == shareholderId && t.Type == TransactionType.SELL)
                .SumAsync(t => t.Quantity);

            var currentShares = totalShares - soldShares;

            return Json(new { currentShares = currentShares });
        }

        // Helper: Validate giao dịch
        private async Task<string> ValidateTransaction(Transaction transaction)
        {
            switch (transaction.Type)
            {
                case TransactionType.BUY:
                    if (!transaction.ToShareholderId.HasValue)
                        return "Giao dịch mua phải có cổ đông mua.";
                    if (transaction.FromShareholderId.HasValue)
                        return "Giao dịch mua không được có cổ đông bán.";
                    break;

                case TransactionType.SELL:
                    if (!transaction.FromShareholderId.HasValue)
                        return "Giao dịch bán phải có cổ đông bán.";
                    if (transaction.ToShareholderId.HasValue)
                        return "Giao dịch bán không được có cổ đông mua.";

                    // Kiểm tra số cổ phần đủ để bán
                    var currentShares = await GetCurrentShares(transaction.FromShareholderId.Value);
                    if (currentShares < transaction.Quantity)
                        return $"Cổ đông chỉ có {currentShares} cổ phần, không đủ để bán {transaction.Quantity} cổ phần.";
                    break;

                case TransactionType.TRANSFER:
                    if (!transaction.FromShareholderId.HasValue || !transaction.ToShareholderId.HasValue)
                        return "Giao dịch chuyển nhượng phải có cả cổ đông chuyển và cổ đông nhận.";
                    if (transaction.FromShareholderId == transaction.ToShareholderId)
                        return "Không thể chuyển nhượng cho chính mình.";

                    // Kiểm tra số cổ phần đủ để chuyển
                    var availableShares = await GetCurrentShares(transaction.FromShareholderId.Value);
                    if (availableShares < transaction.Quantity)
                        return $"Cổ đông chỉ có {availableShares} cổ phần, không đủ để chuyển {transaction.Quantity} cổ phần.";
                    break;
            }

            return null; // Hợp lệ
        }

        // Helper: Lấy số cổ phần hiện tại
        private async Task<int> GetCurrentShares(int shareholderId)
        {
            var totalBought = await _context.Shareholdings
                .Where(sh => sh.ShareholderId == shareholderId)
                .SumAsync(sh => sh.Quantity);

            var totalSold = await _context.Transactions
                .Where(t => t.FromShareholderId == shareholderId && t.Type != TransactionType.BUY)
                .SumAsync(t => t.Quantity);

            var totalReceived = await _context.Transactions
                .Where(t => t.ToShareholderId == shareholderId && t.Type != TransactionType.SELL)
                .SumAsync(t => t.Quantity);

            return totalBought + totalReceived - totalSold;
        }

        // Helper: Cập nhật shareholdings sau giao dịch
        private async Task UpdateShareholdings(Transaction transaction)
        {
            switch (transaction.Type)
            {
                case TransactionType.BUY:
                    // Tạo shareholding mới cho người mua
                    var newHolding = new Shareholding
                    {
                        ShareholderId = transaction.ToShareholderId.Value,
                        Quantity = transaction.Quantity,
                        PurchaseDate = transaction.TransactionDate,
                        Note = $"Giao dịch #{transaction.Id}: Mua {transaction.Quantity} cổ phần"
                    };
                    _context.Shareholdings.Add(newHolding);
                    break;

                case TransactionType.SELL:
                    // Không cần thêm shareholding, giao dịch đã ghi nhận việc bán
                    break;

                case TransactionType.TRANSFER:
                    // Tạo shareholding cho người nhận
                    var transferHolding = new Shareholding
                    {
                        ShareholderId = transaction.ToShareholderId.Value,
                        Quantity = transaction.Quantity,
                        PurchaseDate = transaction.TransactionDate,
                        Note = $"Giao dịch #{transaction.Id}: Nhận chuyển nhượng từ cổ đông #{transaction.FromShareholderId}"
                    };
                    _context.Shareholdings.Add(transferHolding);
                    break;
            }

            await _context.SaveChangesAsync();
        }

        // Helper: Lấy tên hiển thị của enum
        private string GetEnumDisplayName(TransactionType type)
        {
            return type switch
            {
                TransactionType.BUY => "Mua mới",
                TransactionType.SELL => "Bán",
                TransactionType.TRANSFER => "Chuyển nhượng",
                _ => type.ToString()
            };
        }

        // GET: Transactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            ViewBag.Shareholders = new SelectList(_context.Shareholders.OrderBy(s => s.FullName), "Id", "FullName");
            return View(transaction);
        }

        // POST: Transactions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FromShareholderId,ToShareholderId,Quantity,TransactionDate,Type,Note")] Transaction transaction)
        {
            if (id != transaction.Id)
            {
                TempData["ErrorMessage"] = "ID giao dịch không khớp!";
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Validate theo loại giao dịch (tái sử dụng logic từ Create nếu có)
                    string validationError = await ValidateTransaction(transaction);
                    if (!string.IsNullOrEmpty(validationError))
                    {
                        ModelState.AddModelError("", validationError);
                        ViewBag.Shareholders = new SelectList(_context.Shareholders.OrderBy(s => s.FullName), "Id", "FullName");
                        return View(transaction);
                    }

                    _context.Update(transaction);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cập nhật giao dịch thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TransactionExists(transaction.Id))
                    {
                        TempData["ErrorMessage"] = "Giao dịch không tồn tại!";
                        return NotFound();
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Lỗi đồng bộ hóa dữ liệu. Vui lòng thử lại.";
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi cập nhật giao dịch: {ex.Message}");
                }
            }

            ViewBag.Shareholders = new SelectList(_context.Shareholders.OrderBy(s => s.FullName), "Id", "FullName");
            return View(transaction);
        }

        // GET: Transactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions
                .Include(t => t.FromShareholder)
                .Include(t => t.ToShareholder)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // POST: Transactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                TempData["ErrorMessage"] = "Giao dịch không tồn tại!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa giao dịch thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi xóa giao dịch: {ex.Message}";
                return RedirectToAction(nameof(Delete), new { id });
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TransactionExists(int id)
        {
            return _context.Transactions.Any(e => e.Id == id);
        }
    }
}