// Controllers/ShareholdersController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShareholderManagement.Data;
using ShareholderManagement.Models;

namespace ShareholderManagement.Controllers
{
    public class ShareholdersController : Controller
    {
        private readonly ShareholderDbContext _context;

        public ShareholdersController(ShareholderDbContext context)
        {
            _context = context;
        }

        // GET: Shareholders
        public async Task<IActionResult> Index(string searchTerm, int? page)
        {
            var pageSize = 10;
            var pageNumber = page ?? 1;

            var shareholders = _context.Shareholders
                .Include(s => s.Shareholdings)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                shareholders = shareholders.Where(s =>
                    s.FullName.Contains(searchTerm) ||
                    s.IdentityNumber.Contains(searchTerm) ||
                    s.Email.Contains(searchTerm));

                ViewBag.SearchTerm = searchTerm;
            }

            var totalItems = await shareholders.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var shareholderList = await shareholders
                .OrderBy(s => s.FullName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;
            ViewBag.HasPrevious = pageNumber > 1;
            ViewBag.HasNext = pageNumber < totalPages;

            return View(shareholderList);
        }

        // GET: Shareholders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shareholder = await _context.Shareholders
                .Include(s => s.Shareholdings)
                .Include(s => s.DividendPayments)
                    .ThenInclude(dp => dp.Dividend)
                .Include(s => s.FromTransactions)
                .Include(s => s.ToTransactions)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (shareholder == null)
            {
                return NotFound();
            }

            // Tính tổng số cổ tức đã nhận
            ViewBag.TotalDividendReceived = shareholder.DividendPayments
                .Where(dp => dp.PaymentStatus == PaymentStatus.PAID)
                .Sum(dp => dp.Amount);

            return View(shareholder);
        }

        // GET: Shareholders/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Shareholders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,IdentityNumber,Email,Phone,BankAccount,Address")] Shareholder shareholder)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra CMND/CCCD đã tồn tại chưa
                var existingShareholder = await _context.Shareholders
                    .FirstOrDefaultAsync(s => s.IdentityNumber == shareholder.IdentityNumber);

                if (existingShareholder != null)
                {
                    ModelState.AddModelError("IdentityNumber", "CMND/CCCD này đã được đăng ký bởi cổ đông khác.");
                    return View(shareholder);
                }

                shareholder.CreatedAt = DateTime.Now;
                _context.Add(shareholder);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Thêm cổ đông thành công!";
                return RedirectToAction(nameof(Index));
            }
            var errors = ModelState.Values.SelectMany(v => v.Errors)
                                 .Select(e => e.ErrorMessage);
            TempData["ErrorMessage"] = string.Join(" | ", errors);
            return View(shareholder);
        }

        // GET: Shareholders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shareholder = await _context.Shareholders.FindAsync(id);
            if (shareholder == null)
            {
                return NotFound();
            }
            return View(shareholder);
        }

        // POST: Shareholders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,IdentityNumber,Email,Phone,BankAccount,Address,CreatedAt")] Shareholder shareholder)
        {
            if (id != shareholder.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Kiểm tra CMND/CCCD trùng với cổ đông khác
                    var existingShareholder = await _context.Shareholders
                        .FirstOrDefaultAsync(s => s.IdentityNumber == shareholder.IdentityNumber && s.Id != id);

                    if (existingShareholder != null)
                    {
                        ModelState.AddModelError("IdentityNumber", "CMND/CCCD này đã được đăng ký bởi cổ đông khác.");
                        return View(shareholder);
                    }

                    _context.Update(shareholder);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cập nhật thông tin cổ đông thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShareholderExists(shareholder.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(shareholder);
        }

        // GET: Shareholders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shareholder = await _context.Shareholders
                .Include(s => s.Shareholdings)
                .Include(s => s.DividendPayments)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (shareholder == null)
            {
                return NotFound();
            }

            // Kiểm tra xem có thể xóa không
            ViewBag.CanDelete = !shareholder.Shareholdings.Any() && !shareholder.DividendPayments.Any();
            ViewBag.DeleteWarning = shareholder.Shareholdings.Any() ?
                "Cổ đông này đang sở hữu cổ phần, không thể xóa!" :
                shareholder.DividendPayments.Any() ?
                "Cổ đông này có lịch sử cổ tức, không thể xóa!" : "";

            return View(shareholder);
        }

        // POST: Shareholders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shareholder = await _context.Shareholders
                .Include(s => s.Shareholdings)
                .Include(s => s.DividendPayments)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shareholder != null)
            {
                // Kiểm tra ràng buộc trước khi xóa
                if (shareholder.Shareholdings.Any() || shareholder.DividendPayments.Any())
                {
                    TempData["ErrorMessage"] = "Không thể xóa cổ đông này vì đang có dữ liệu liên quan!";
                    return RedirectToAction(nameof(Delete), new { id = id });
                }

                _context.Shareholders.Remove(shareholder);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Xóa cổ đông thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        // AJAX: Tìm kiếm cổ đông cho dropdown
        [HttpGet]
        public async Task<JsonResult> SearchShareholders(string term)
        {
            var shareholders = await _context.Shareholders
                .Where(s => s.FullName.Contains(term) || s.IdentityNumber.Contains(term))
                .Take(10)
                .Select(s => new {
                    Id = s.Id,
                    Text = $"{s.FullName} ({s.IdentityNumber})",
                    TotalShares = s.Shareholdings.Sum(sh => sh.Quantity)
                })
                .ToListAsync();

            return Json(shareholders);
        }

        private bool ShareholderExists(int id)
        {
            return _context.Shareholders.Any(e => e.Id == id);
        }
    }
}