using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Purchasing
{
    public class GoodsReceiptRejectViewModel
    {
        [Required]
        public int GoodsReceiptId { get; set; }

        [Required]
        [StringLength(1000, MinimumLength = 5)]
        public string RejectionReason { get; set; } = string.Empty;
    }
}