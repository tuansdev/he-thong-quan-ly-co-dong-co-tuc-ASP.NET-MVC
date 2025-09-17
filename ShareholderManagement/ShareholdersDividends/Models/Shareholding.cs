using System.ComponentModel.DataAnnotations;

namespace ShareholderManagement.Models
{
    public class Shareholding
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Cổ đông")]
        public int ShareholderId { get; set; }

        [Required(ErrorMessage = "Số lượng cổ phần không được để trống")]
        [Display(Name = "Số lượng cổ phần")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng cổ phần phải lớn hơn 0")]
        public int Quantity { get; set; }

        [Required]
        [Display(Name = "Ngày mua")]
        [DataType(DataType.Date)]
        public DateTime PurchaseDate { get; set; }

        [Display(Name = "Ghi chú")]
        [StringLength(255)]
        public string Note { get; set; }

        // Navigation Properties
        public virtual Shareholder Shareholder { get; set; }
    }
}
