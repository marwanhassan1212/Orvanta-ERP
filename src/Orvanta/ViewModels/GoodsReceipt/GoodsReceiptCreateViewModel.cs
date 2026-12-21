using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Purchasing
{
    public class GoodsReceiptCreateViewModel
    {
        [Required]
        public int PurchaseOrderId { get; set; }

        [Required]
        public int WarehouseId { get; set; }

        [Required]
        public DateTime ReceiptDate { get; set; } = DateTime.Today;

        [StringLength(1000)]
        public string? Notes { get; set; }
        public List<GoodsReceiptItemCreateViewModel> Items { get; set; } = new();
        public IEnumerable<SelectListItem> PurchaseOrders { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();

    }
}