using System.ComponentModel.DataAnnotations;

namespace ShareholderManagement.Models
{
    public enum TransactionType
    {
        [Display(Name = "Mua mới")]
        BUY,
        [Display(Name = "Bán")]
        SELL,
        [Display(Name = "Chuyển nhượng")]
        TRANSFER
    }
    public class Transaction
    {
        public int Id { get; set; }

        [Display(Name = "Từ cổ đông")]
        public int? FromShareholderId { get; set; }

        [Display(Name = "Đến cổ đông")]
        public int? ToShareholderId { get; set; }

        [Required(ErrorMessage = "Số lượng không được để trống")]
        [Display(Name = "Số lượng cổ phần")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }

        [Required]
        [Display(Name = "Ngày giao dịch")]
        [DataType(DataType.Date)]
        public DateTime TransactionDate { get; set; }

        [Required]
        [Display(Name = "Loại giao dịch")]
        public TransactionType Type { get; set; }

        [Display(Name = "Ghi chú")]
        [StringLength(255)]
        public string Note { get; set; }

        // Navigation Properties
        public virtual Shareholder? FromShareholder { get; set; } 
        public virtual Shareholder? ToShareholder { get; set; }
    }
}
