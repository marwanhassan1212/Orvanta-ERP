
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Deliveries
{
    public class DeliveryItemEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public int SalesOrderItemId { get; set; }

        [Required]
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal OrderedQuantity { get; set; }
        public decimal PreviouslyAllocatedQuantity { get; set; }
        public decimal RemainingQuantity { get; set; }

        [Required]
        [Range(typeof(decimal), "0.001", "999999999999")]
        public decimal Quantity { get; set; }
    }
}
