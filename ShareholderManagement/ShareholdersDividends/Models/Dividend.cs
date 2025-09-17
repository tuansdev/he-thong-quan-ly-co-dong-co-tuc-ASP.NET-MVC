using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareholderManagement.Models
{
    public enum DividendType
    {
        [Display(Name = "Tiền mặt")]
        CASH,
        [Display(Name = "Cổ phiếu")]
        STOCK
    }

    public enum DividendStatus
    {
        [Display(Name = "Nháp")]
        DRAFT,
        [Display(Name = "Đã thanh toán")]
        PAID,
        [Display(Name = "Thanh toán một phần")]
        PARTLY_PAID
    }

    public class Dividend
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ngày công bố")]
        [DataType(DataType.Date)]
        public DateTime DeclarationDate { get; set; }

        [Required]
        [Display(Name = "Ngày chốt quyền")]
        [DataType(DataType.Date)]
        public DateTime RecordDate { get; set; }

        [Required(ErrorMessage = "Cổ tức/cổ phần không được để trống")]
        [Display(Name = "Cổ tức mỗi cổ phần (VNĐ)")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cổ tức phải lớn hơn 0")]
        public decimal DividendPerShare { get; set; }

        [Required]
        [Display(Name = "Hình thức")]
        public DividendType Type { get; set; }

        [Display(Name = "Trạng thái")]
        public DividendStatus Status { get; set; } = DividendStatus.DRAFT;

        [Display(Name = "Ghi chú")]
        [StringLength(255)]
        public string Note { get; set; } = string.Empty;

        // Navigation Properties
        public virtual ICollection<DividendPayment> DividendPayments { get; set; } = new List<DividendPayment>();

        // Computed Properties
        [NotMapped]
        [Display(Name = "Tổng số tiền cổ tức")]
        public decimal TotalDividendAmount => DividendPayments?.Sum(dp => dp.Amount) ?? 0;

        [NotMapped]
        [Display(Name = "Số cổ đông thụ hưởng")]
        public int ShareholderCount => DividendPayments?.Count ?? 0;

        [NotMapped]
        public string StatusDisplayName => Status switch
        {
            DividendStatus.DRAFT => "Nháp",
            DividendStatus.PAID => "Đã thanh toán",
            DividendStatus.PARTLY_PAID => "Thanh toán một phần",
            _ => Status.ToString()
        };

        // Computed Properties cho trạng thái thanh toán
        [NotMapped]
        public decimal TotalPaidAmount => DividendPayments?.Where(dp => dp.PaymentStatus == PaymentStatus.PAID).Sum(dp => dp.Amount) ?? 0;

        [NotMapped]
        public decimal TotalUnpaidAmount => DividendPayments?.Where(dp => dp.PaymentStatus == PaymentStatus.UNPAID).Sum(dp => dp.Amount) ?? 0;

        [NotMapped]
        public int PaidShareholderCount => DividendPayments?.Count(dp => dp.PaymentStatus == PaymentStatus.PAID) ?? 0;

        [NotMapped]
        public int UnpaidShareholderCount => DividendPayments?.Count(dp => dp.PaymentStatus == PaymentStatus.UNPAID) ?? 0;

        // Property để kiểm tra có DividendPayments hay không
        [NotMapped]
        public bool HasCalculatedPayments => DividendPayments?.Any() == true;
    }
}