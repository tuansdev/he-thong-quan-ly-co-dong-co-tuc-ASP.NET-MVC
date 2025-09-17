using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace ShareholderManagement.Models
{
    public class Shareholder
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [Display(Name = "Họ và tên")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "CMND/CCCD không được để trống")]
        [Display(Name = "CMND/CCCD")]
        [StringLength(50)]
        public string IdentityNumber { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Số điện thoại")]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Số tài khoản ngân hàng")]
        [StringLength(100)]
        public string BankAccount { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ")]
        [StringLength(255)]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<Shareholding> Shareholdings { get; set; } = new List<Shareholding>();
        public virtual ICollection<Transaction> FromTransactions { get; set; } = new List<Transaction>();
        public virtual ICollection<Transaction> ToTransactions { get; set; } = new List<Transaction>();
        public virtual ICollection<DividendPayment> DividendPayments { get; set; } = new List<DividendPayment>();

        // Computed Properties
        [NotMapped]
        [Display(Name = "Tổng số cổ phần")]
        public int TotalShares => Shareholdings?.Sum(s => s.Quantity) ?? 0;
    }
}
