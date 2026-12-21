
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseInvoiceRejectViewModel
    {
        public int PurchaseInvoiceId { get; set; }

        [Required(ErrorMessage = "Rejection reason is required.")]
        [StringLength(500, MinimumLength = 5,
            ErrorMessage = "Rejection reason must be between 5 and 500 characters.")]
        public string RejectionReason { get; set; } = string.Empty;
    }
}
