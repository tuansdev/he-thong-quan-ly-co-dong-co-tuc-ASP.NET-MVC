using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShareholderManagement.Models
{
    public enum PaymentStatus
    {
        [Display(Name = "Chưa thanh toán")]
        UNPAID,
        [Display(Name = "Đã thanh toán")]
        PAID
    }

    public class DividendPayment
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Đợt cổ tức")]
        public int DividendId { get; set; }

        [Required]
        [Display(Name = "Cổ đông")]
        public int ShareholderId { get; set; }

        [Display(Name = "Số cổ phần tại ngày chốt")]
        public int SharesAtRecordDate { get; set; }

        [Display(Name = "Số tiền cổ tức")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Display(Name = "Trạng thái thanh toán")]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.UNPAID;

        [Display(Name = "Ngày thanh toán")]
        [DataType(DataType.Date)]
        public DateTime? PaymentDate { get; set; }

        // Navigation Properties
        public virtual Dividend Dividend { get; set; } 
        public virtual Shareholder Shareholder { get; set; } 
    }
}
