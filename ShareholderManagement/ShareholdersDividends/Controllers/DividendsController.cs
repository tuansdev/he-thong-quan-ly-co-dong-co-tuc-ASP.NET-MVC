// Controllers/DividendsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShareholderManagement.Data;
using ShareholderManagement.Models;
using System.Text;
using System.Data;

namespace ShareholderManagement.Controllers
{
    public class DividendsController : Controller
    {
        private readonly ShareholderDbContext _context;

        public DividendsController(ShareholderDbContext context)
        {
            _context = context;
        }

        // GET: Dividends
        public async Task<IActionResult> Index()
        {
            var dividends = await _context.Dividends
                .Include(d => d.DividendPayments)
                .OrderByDescending(d => d.RecordDate)
                .ToListAsync();

            // Tính toán thông tin dự kiến cho các cổ tức chưa có DividendPayments
            foreach (var dividend in dividends.Where(d => !d.DividendPayments.Any()))
            {
                var estimatedInfo = await GetEstimatedDividendInfo(dividend.RecordDate, dividend.DividendPerShare);
                ViewData[$"EstimatedShareholderCount_{dividend.Id}"] = estimatedInfo.ShareholderCount;
                ViewData[$"EstimatedTotalAmount_{dividend.Id}"] = estimatedInfo.TotalAmount;
            }

            return View(dividends);
        }

        // GET: Dividends/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dividend = await _context.Dividends
                .Include(d => d.DividendPayments)
                    .ThenInclude(dp => dp.Shareholder)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dividend == null)
            {
                return NotFound();
            }

            // Tính toán thống kê
            if (dividend.DividendPayments.Any())
            {
                ViewBag.TotalPaid = dividend.DividendPayments
                    .Where(dp => dp.PaymentStatus == PaymentStatus.PAID)
                    .Sum(dp => dp.Amount);

                ViewBag.TotalUnpaid = dividend.DividendPayments
                    .Where(dp => dp.PaymentStatus == PaymentStatus.UNPAID)
                    .Sum(dp => dp.Amount);

                ViewBag.PaidCount = dividend.DividendPayments.Count(dp => dp.PaymentStatus == PaymentStatus.PAID);
                ViewBag.UnpaidCount = dividend.DividendPayments.Count(dp => dp.PaymentStatus == PaymentStatus.UNPAID);
            }
            else
            {
                // Nếu chưa có DividendPayments, hiển thị thông tin dự kiến
                var estimatedInfo = await GetEstimatedDividendInfo(dividend.RecordDate, dividend.DividendPerShare);
                ViewBag.EstimatedShareholderCount = estimatedInfo.ShareholderCount;
                ViewBag.EstimatedTotalAmount = estimatedInfo.TotalAmount;
                ViewBag.TotalPaid = 0;
                ViewBag.TotalUnpaid = estimatedInfo.TotalAmount;
                ViewBag.PaidCount = 0;
                ViewBag.UnpaidCount = estimatedInfo.ShareholderCount;
            }

            return View(dividend);
        }

        // GET: Dividends/Create
        public async Task<IActionResult> Create()
        {
            var dividend = new Dividend
            {
                DeclarationDate = DateTime.Now.Date,
                RecordDate = DateTime.Now.Date,
                DividendPerShare = 1000 // Giá trị mặc định để tính toán dự kiến
            };

            // Tính toán thông tin dự kiến với giá trị mặc định
            var estimatedInfo = await GetEstimatedDividendInfo(dividend.RecordDate, dividend.DividendPerShare);
            ViewBag.EstimatedShareholderCount = estimatedInfo.ShareholderCount;
            ViewBag.EstimatedTotalAmount = estimatedInfo.TotalAmount;

            return View(dividend);
        }

        // POST: Dividends/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DeclarationDate,RecordDate,DividendPerShare,Type,Note")] Dividend dividend)
        {
            if (ModelState.IsValid)
            {
                // Validation: RecordDate must not be before DeclarationDate
                if (dividend.RecordDate < dividend.DeclarationDate)
                {
                    ModelState.AddModelError("RecordDate", "Ngày chốt quyền không được trước ngày công bố.");
                    TempData["ErrorMessage"] = "Không thể tạo cổ tức: Ngày chốt quyền không hợp lệ.";

                    // Tính toán lại thông tin dự kiến khi có lỗi
                    var estimatedInfo = await GetEstimatedDividendInfo(dividend.RecordDate, dividend.DividendPerShare);
                    ViewBag.EstimatedShareholderCount = estimatedInfo.ShareholderCount;
                    ViewBag.EstimatedTotalAmount = estimatedInfo.TotalAmount;

                    return View(dividend);
                }

                dividend.Status = DividendStatus.DRAFT;
                _context.Add(dividend);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Tạo đợt cổ tức thành công! Hãy tính toán cổ tức cho từng cổ đông.";
                return RedirectToAction("Calculate", new { id = dividend.Id });
            }

            // If model state is invalid, show error message and recalculate estimated info
            var errorEstimatedInfo = await GetEstimatedDividendInfo(dividend.RecordDate, dividend.DividendPerShare);
            ViewBag.EstimatedShareholderCount = errorEstimatedInfo.ShareholderCount;
            ViewBag.EstimatedTotalAmount = errorEstimatedInfo.TotalAmount;

            TempData["ErrorMessage"] = "Không thể tạo cổ tức do lỗi dữ liệu. Vui lòng kiểm tra lại.";
            return View(dividend);
        }

        // Method để tính toán thông tin dự kiến
        private async Task<(int ShareholderCount, decimal TotalAmount)> GetEstimatedDividendInfo(DateTime recordDate, decimal dividendPerShare)
        {
            var shareholders = await _context.Shareholders
                .Include(s => s.Shareholdings)
                .ToListAsync();

            int shareholderCount = 0;
            decimal totalAmount = 0;

            foreach (var shareholder in shareholders)
            {
                var sharesAtRecordDate = shareholder.Shareholdings
                    .Where(sh => sh.PurchaseDate <= recordDate)
                    .Sum(sh => sh.Quantity);

                if (sharesAtRecordDate > 0)
                {
                    shareholderCount++;
                    totalAmount += sharesAtRecordDate * dividendPerShare;
                }
            }

            return (shareholderCount, totalAmount);
        }

        // AJAX method để cập nhật thông tin dự kiến khi thay đổi ngày chốt quyền hoặc cổ tức/cổ phần
        [HttpPost]
        public async Task<IActionResult> GetEstimatedInfo(DateTime recordDate, decimal dividendPerShare)
        {
            try
            {
                var estimatedInfo = await GetEstimatedDividendInfo(recordDate, dividendPerShare);
                return Json(new
                {
                    success = true,
                    shareholderCount = estimatedInfo.ShareholderCount,
                    totalAmount = estimatedInfo.TotalAmount.ToString("N0")
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Dividends/Calculate/5 - Tính toán cổ tức cho cổ đông
        private async Task CalculateDividendPayments(int dividendId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Kiểm tra dividend tồn tại
                var dividend = await _context.Dividends.FindAsync(dividendId);
                if (dividend == null)
                {
                    throw new Exception($"Không tìm thấy đợt cổ tức với ID {dividendId}.");
                }

                // 2. Xóa các payment cũ (nếu có)
                var existingPayments = await _context.DividendPayments
                    .Where(dp => dp.DividendId == dividendId)
                    .ToListAsync();

                if (existingPayments.Any())
                {
                    _context.DividendPayments.RemoveRange(existingPayments);
                    await _context.SaveChangesAsync();
                }

                // 3. Lấy danh sách cổ đông có cổ phần hợp lệ (chỉ lấy Id và FullName)
                var eligibleShareholders = await _context.Shareholders
                    .Where(s => s.Shareholdings.Any(sh => sh.PurchaseDate <= dividend.RecordDate))
                    .Select(s => new { s.Id, s.FullName, s.IdentityNumber })
                    .ToListAsync();

                if (!eligibleShareholders.Any())
                {
                    throw new Exception($"Không có cổ đông nào có cổ phần trước ngày chốt quyền {dividend.RecordDate:dd/MM/yyyy}");
                }

                // 4. Tạo payment cho từng cổ đông
                var paymentsToCreate = new List<DividendPayment>();

                foreach (var shareholder in eligibleShareholders)
                {
                    // Kiểm tra IdentityNumber
                    if (string.IsNullOrWhiteSpace(shareholder.IdentityNumber))
                    {
                        throw new Exception($"Cổ đông {shareholder.FullName} (ID: {shareholder.Id}) có số CMND/CCCD rỗng. Vui lòng cập nhật dữ liệu.");
                    }

                    // Tính tổng số cổ phần
                    var totalShares = await _context.Shareholdings
                        .Where(sh => sh.ShareholderId == shareholder.Id && sh.PurchaseDate <= dividend.RecordDate)
                        .SumAsync(sh => sh.Quantity);

                    if (totalShares <= 0)
                    {
                        continue;
                    }

                    var dividendAmount = totalShares * dividend.DividendPerShare;

                    // Tạo payment record
                    var payment = new DividendPayment
                    {
                        DividendId = dividendId,
                        ShareholderId = shareholder.Id, // Chỉ dùng FK
                        SharesAtRecordDate = totalShares,
                        Amount = dividendAmount,
                        PaymentStatus = PaymentStatus.UNPAID,
                        PaymentDate = null
                    };

                    // Validate payment
                    if (payment.DividendId <= 0 || payment.ShareholderId <= 0 || payment.Amount < 0)
                    {
                        throw new Exception($"Invalid payment data for shareholder {shareholder.FullName}");
                    }

                    paymentsToCreate.Add(payment);
                }

                if (!paymentsToCreate.Any())
                {
                    throw new Exception("Không có khoản thanh toán nào được tạo. Vui lòng kiểm tra dữ liệu cổ phần.");
                }

                // 5. Thêm payments vào database từng batch
                const int batchSize = 50;
                for (int i = 0; i < paymentsToCreate.Count; i += batchSize)
                {
                    var batch = paymentsToCreate.Skip(i).Take(batchSize).ToList();

                    // Log trạng thái ChangeTracker trước khi lưu
                    var trackedShareholders = _context.ChangeTracker.Entries<Shareholder>()
                        .Where(e => e.State == EntityState.Added)
                        .Select(e => new { e.Entity.Id, e.Entity.IdentityNumber });
                    if (trackedShareholders.Any())
                    {
                        throw new Exception("EF Core đang cố gắng thêm bản ghi Shareholder mới không mong muốn. Kiểm tra trạng thái ChangeTracker.");
                    }

                    _context.DividendPayments.AddRange(batch);
                    await _context.SaveChangesAsync();
                }

                // 6. Commit transaction
                await transaction.CommitAsync();

                // 7. Cập nhật status của dividend
                dividend.Status = DividendStatus.DRAFT;
                _context.Dividends.Update(dividend);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        // Tính toán cổ tức
        //
        public async Task<IActionResult> Calculate(int? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đợt cổ tức.";
                return RedirectToAction("Index");
            }

            try
            {
                var dividend = await _context.Dividends
                    .Include(d => d.DividendPayments)
                        .ThenInclude(dp => dp.Shareholder)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (dividend == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy đợt cổ tức.";
                    return RedirectToAction("Index");
                }

                // Kiểm tra điều kiện trước khi tính toán
                if (!dividend.DividendPayments.Any())
                {
                    // Pre-validation checks
                    var shareholderCount = await _context.Shareholders.CountAsync();
                    if (shareholderCount == 0)
                    {
                        TempData["ErrorMessage"] = "Không có cổ đông nào trong hệ thống. Vui lòng thêm cổ đông trước.";
                        return RedirectToAction("Index");
                    }

                    var validShareholdingsCount = await _context.Shareholdings
                        .CountAsync(sh => sh.PurchaseDate <= dividend.RecordDate);

                    if (validShareholdingsCount == 0)
                    {
                        TempData["ErrorMessage"] = $"Không có cổ phần nào được mua trước ngày chốt quyền ({dividend.RecordDate:dd/MM/yyyy}).";
                        return RedirectToAction("Index");
                    }

                    // Perform calculation
                    await CalculateDividendPayments(dividend.Id);

                    // Reload data
                    dividend = await _context.Dividends
                        .Include(d => d.DividendPayments)
                            .ThenInclude(dp => dp.Shareholder)
                        .FirstOrDefaultAsync(d => d.Id == id);

                    if (dividend?.DividendPayments?.Any() != true)
                    {
                        TempData["ErrorMessage"] = "Không thể tạo được khoản thanh toán nào. Vui lòng kiểm tra dữ liệu.";
                        return RedirectToAction("Index");
                    }

                    TempData["SuccessMessage"] = $"Đã tính toán thành công cho {dividend.DividendPayments.Count} cổ đông!";
                }

                // Calculate statistics
                ViewBag.TotalPaid = dividend.DividendPayments
                    .Where(dp => dp.PaymentStatus == PaymentStatus.PAID)
                    .Sum(dp => dp.Amount);
                ViewBag.TotalUnpaid = dividend.DividendPayments
                    .Where(dp => dp.PaymentStatus == PaymentStatus.UNPAID)
                    .Sum(dp => dp.Amount);
                ViewBag.PaidCount = dividend.DividendPayments
                    .Count(dp => dp.PaymentStatus == PaymentStatus.PAID);
                ViewBag.UnpaidCount = dividend.DividendPayments
                    .Count(dp => dp.PaymentStatus == PaymentStatus.UNPAID);

                return View(dividend);
            }
            catch (Exception ex)
            {
                string errorMessage = "Có lỗi xảy ra khi tính toán cổ tức";
                if (ex.Message.Contains("ix_shareholders_identitynumber"))
                {
                    errorMessage = "Lỗi dữ liệu: Số CMND/CCCD bị trùng lặp hoặc rỗng trong bảng Shareholders. Vui lòng kiểm tra và sửa dữ liệu.";
                }
                else if (ex.Message.Contains("foreign key") || ex.Message.Contains("khóa ngoại"))
                {
                    errorMessage = "Lỗi ràng buộc dữ liệu. Vui lòng kiểm tra tính toàn vẹn của cơ sở dữ liệu.";
                }
                else if (ex.Message.Contains("dividendpayments") || ex.Message.Contains("đã tồn tại khoản thanh toán"))
                {
                    errorMessage = "Đã tồn tại khoản thanh toán cho cổ đông trong đợt cổ tức này.";
                }
                else if (ex.Message.Contains("timeout"))
                {
                    errorMessage = "Thời gian xử lý quá lâu. Vui lòng thử lại.";
                }
                else if (!string.IsNullOrEmpty(ex.Message))
                {
                    errorMessage = ex.Message;
                }

                TempData["ErrorMessage"] = $"{errorMessage}. Vui lòng kiểm tra log để biết chi tiết.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsPaid(int paymentId)
        {
            var payment = await _context.DividendPayments.FindAsync(paymentId);
            if (payment == null)
            {
                return Json(new { success = false, message = "Không tìm thấy khoản thanh toán." });
            }

            try
            {
                payment.PaymentStatus = PaymentStatus.PAID;
                payment.PaymentDate = DateTime.Now;
                await _context.SaveChangesAsync();

                await UpdateDividendStatus(payment.DividendId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Có lỗi xảy ra khi đánh dấu thanh toán. Chi tiết: {ex.Message}" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsUnpaid(int paymentId)
        {
            var payment = await _context.DividendPayments.FindAsync(paymentId);
            if (payment == null)
            {
                return Json(new { success = false, message = "Không tìm thấy khoản thanh toán." });
            }

            try
            {
                payment.PaymentStatus = PaymentStatus.UNPAID;
                payment.PaymentDate = null;
                await _context.SaveChangesAsync();

                await UpdateDividendStatus(payment.DividendId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Có lỗi xảy ra khi đánh dấu chưa thanh toán. Chi tiết: {ex.Message}" });
            }
        }

        // GET: Export to Excel
        public async Task<IActionResult> ExportPayments(int dividendId)
        {
            var dividend = await _context.Dividends
                .Include(d => d.DividendPayments)
                    .ThenInclude(dp => dp.Shareholder)
                .FirstOrDefaultAsync(d => d.Id == dividendId);

            if (dividend == null)
            {
                return NotFound();
            }

            var csv = new StringBuilder();
            csv.AppendLine("Họ tên,CMND/CCCD,Số tài khoản,Số cổ phần,Cổ tức/cổ phần,Tổng cổ tức,Trạng thái,Ngày thanh toán");

            foreach (var payment in dividend.DividendPayments.OrderBy(p => p.Shareholder.FullName))
            {
                csv.AppendLine($"{payment.Shareholder.FullName}," +
                             $"{payment.Shareholder.IdentityNumber}," +
                             $"{payment.Shareholder.BankAccount}," +
                             $"{payment.SharesAtRecordDate:N0}," +
                             $"{dividend.DividendPerShare:N0}," +
                             $"{payment.Amount:N0}," +
                             $"{(payment.PaymentStatus == PaymentStatus.PAID ? "Đã thanh toán" : "Chưa thanh toán")}," +
                             $"{payment.PaymentDate?.ToString("dd/MM/yyyy")}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            var fileName = $"DanhSachChiTraCoTuc_{dividend.RecordDate:yyyyMMdd}.csv";

            return File(bytes, "text/csv", fileName);
        }

        // Helper: Cập nhật trạng thái đợt cổ tức
        private async Task UpdateDividendStatus(int dividendId)
        {
            try
            {
                var dividend = await _context.Dividends
                    .Include(d => d.DividendPayments)
                    .FirstOrDefaultAsync(d => d.Id == dividendId);

                if (dividend == null) return;

                var totalPayments = dividend.DividendPayments.Count;
                var paidPayments = dividend.DividendPayments.Count(dp => dp.PaymentStatus == PaymentStatus.PAID);

                if (paidPayments == 0)
                {
                    dividend.Status = DividendStatus.DRAFT;
                }
                else if (paidPayments == totalPayments)
                {
                    dividend.Status = DividendStatus.PAID;
                }
                else
                {
                    dividend.Status = DividendStatus.PARTLY_PAID;
                }

                // Đảm bảo Note không bị null
                if (dividend.Note == null)
                {
                    dividend.Note = string.Empty;
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw; // Ném lại lỗi để controller xử lý
            }
        }

        // GET: Dividends/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đợt cổ tức.";
                return RedirectToAction(nameof(Index));
            }

            var dividend = await _context.Dividends.FindAsync(id);
            if (dividend == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đợt cổ tức.";
                return RedirectToAction(nameof(Index));
            }

            // Tính toán thông tin dự kiến cho form edit
            var estimatedInfo = await GetEstimatedDividendInfo(dividend.RecordDate, dividend.DividendPerShare);
            ViewBag.EstimatedShareholderCount = estimatedInfo.ShareholderCount;
            ViewBag.EstimatedTotalAmount = estimatedInfo.TotalAmount;

            return View(dividend);
        }

        // POST: Dividends/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DeclarationDate,RecordDate,DividendPerShare,Type,Note")] Dividend dividend)
        {
            if (id != dividend.Id)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đợt cổ tức.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                if (dividend.RecordDate < dividend.DeclarationDate)
                {
                    ModelState.AddModelError("RecordDate", "Ngày chốt quyền không được trước ngày công bố.");
                    TempData["ErrorMessage"] = "Không thể cập nhật cổ tức: Ngày chốt quyền không hợp lệ.";

                    // Tính toán lại thông tin dự kiến khi có lỗi
                    var errorEstimatedInfo = await GetEstimatedDividendInfo(dividend.RecordDate, dividend.DividendPerShare);
                    ViewBag.EstimatedShareholderCount = errorEstimatedInfo.ShareholderCount;
                    ViewBag.EstimatedTotalAmount = errorEstimatedInfo.TotalAmount;

                    return View(dividend);
                }

                try
                {
                    var existingDividend = await _context.Dividends.FindAsync(id);
                    if (existingDividend == null)
                    {
                        TempData["ErrorMessage"] = "Không tìm thấy đợt cổ tức.";
                        return RedirectToAction(nameof(Index));
                    }

                    // Cập nhật các thuộc tính
                    existingDividend.DeclarationDate = dividend.DeclarationDate;
                    existingDividend.RecordDate = dividend.RecordDate;
                    existingDividend.DividendPerShare = dividend.DividendPerShare;
                    existingDividend.Type = dividend.Type;
                    existingDividend.Note = dividend.Note;
                    // Giữ nguyên Status từ cơ sở dữ liệu

                    _context.Update(existingDividend);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cập nhật thông tin đợt cổ tức thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DividendExists(dividend.Id))
                    {
                        TempData["ErrorMessage"] = "Không tìm thấy đợt cổ tức.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Lỗi đồng bộ dữ liệu. Vui lòng thử lại.";

                        // Tính toán lại thông tin dự kiến khi có lỗi
                        var concurrencyEstimatedInfo = await GetEstimatedDividendInfo(dividend.RecordDate, dividend.DividendPerShare);
                        ViewBag.EstimatedShareholderCount = concurrencyEstimatedInfo.ShareholderCount;
                        ViewBag.EstimatedTotalAmount = concurrencyEstimatedInfo.TotalAmount;

                        return View(dividend);
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Có lỗi xảy ra khi cập nhật cổ tức: {ex.Message}";

                    // Tính toán lại thông tin dự kiến khi có lỗi
                    var exceptionEstimatedInfo = await GetEstimatedDividendInfo(dividend.RecordDate, dividend.DividendPerShare);
                    ViewBag.EstimatedShareholderCount = exceptionEstimatedInfo.ShareholderCount;
                    ViewBag.EstimatedTotalAmount = exceptionEstimatedInfo.TotalAmount;

                    return View(dividend);
                }
            }

            // Cung cấp chi tiết lỗi xác thực
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            TempData["ErrorMessage"] = $"Không thể cập nhật cổ tức do lỗi dữ liệu: {string.Join("; ", errors)}";

            // Tính toán lại thông tin dự kiến khi có lỗi validation
            var validationEstimatedInfo = await GetEstimatedDividendInfo(dividend.RecordDate, dividend.DividendPerShare);
            ViewBag.EstimatedShareholderCount = validationEstimatedInfo.ShareholderCount;
            ViewBag.EstimatedTotalAmount = validationEstimatedInfo.TotalAmount;

            return View(dividend);
        }

        // GET: Dividends/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đợt cổ tức.";
                return RedirectToAction(nameof(Index));
            }

            var dividend = await _context.Dividends
                .Include(d => d.DividendPayments)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dividend == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đợt cổ tức.";
                return RedirectToAction(nameof(Index));
            }

            return View(dividend);
        }

        // POST: Dividends/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dividend = await _context.Dividends
                .Include(d => d.DividendPayments)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dividend == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đợt cổ tức.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Dividends.Remove(dividend);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Xóa đợt cổ tức thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa cổ tức. Vui lòng thử lại.";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool DividendExists(int id)
        {
            return _context.Dividends.Any(e => e.Id == id);
        }

        // POST: Dividends/RecalculateDividends
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecalculateDividends(int dividendId)
        {
            try
            {
                var dividend = await _context.Dividends
                    .FirstOrDefaultAsync(d => d.Id == dividendId);

                if (dividend == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy đợt cổ tức.";
                    return RedirectToAction(nameof(Index));
                }

                // Kiểm tra điều kiện trước khi tính toán lại
                var shareholderCount = await _context.Shareholders.CountAsync();
                if (shareholderCount == 0)
                {
                    TempData["ErrorMessage"] = "Không có cổ đông nào trong hệ thống. Vui lòng thêm cổ đông trước.";
                    return RedirectToAction(nameof(Index));
                }

                var validShareholdingsCount = await _context.Shareholdings
                    .CountAsync(sh => sh.PurchaseDate <= dividend.RecordDate);

                if (validShareholdingsCount == 0)
                {
                    TempData["ErrorMessage"] = $"Không có cổ phần nào được mua trước ngày chốt quyền ({dividend.RecordDate:dd/MM/yyyy}).";
                    return RedirectToAction(nameof(Index));
                }

                // Tái sử dụng logic tính toán
                await CalculateDividendPayments(dividendId);

                // Reload data để hiển thị
                dividend = await _context.Dividends
                    .Include(d => d.DividendPayments)
                        .ThenInclude(dp => dp.Shareholder)
                    .FirstOrDefaultAsync(d => d.Id == dividendId);

                if (dividend?.DividendPayments?.Any() != true)
                {
                    TempData["ErrorMessage"] = "Không thể tạo được khoản thanh toán nào. Vui lòng kiểm tra dữ liệu.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = $"Đã tính toán lại thành công cho {dividend.DividendPayments.Count} cổ đông!";
                return RedirectToAction(nameof(Details), new { id = dividendId });
            }
            catch (Exception ex)
            {
                string errorMessage = "Có lỗi xảy ra khi tính toán lại cổ tức";
                if (ex.Message.Contains("ix_shareholders_identitynumber"))
                {
                    errorMessage = "Lỗi dữ liệu: Số CMND/CCCD bị trùng lặp hoặc rỗng trong bảng Shareholders. Vui lòng kiểm tra và sửa dữ liệu.";
                }
                else if (ex.Message.Contains("foreign key") || ex.Message.Contains("khóa ngoại"))
                {
                    errorMessage = "Lỗi ràng buộc dữ liệu. Vui lòng kiểm tra tính toàn vẹn của cơ sở dữ liệu.";
                }
                else if (ex.Message.Contains("dividendpayments") || ex.Message.Contains("đã tồn tại khoản thanh toán"))
                {
                    errorMessage = "Đã tồn tại khoản thanh toán cho cổ đông trong đợt cổ tức này.";
                }
                else if (ex.Message.Contains("timeout"))
                {
                    errorMessage = "Thời gian xử lý quá lâu. Vui lòng thử lại.";
                }
                else if (!string.IsNullOrEmpty(ex.Message))
                {
                    errorMessage = ex.Message;
                }

                TempData["ErrorMessage"] = errorMessage;
                return RedirectToAction(nameof(Index));
            }
        }
    }

}