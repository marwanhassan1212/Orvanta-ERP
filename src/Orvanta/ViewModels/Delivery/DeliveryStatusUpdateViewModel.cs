
using System.ComponentModel.DataAnnotations;
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Deliveries
{
    public class DeliveryStatusUpdateViewModel
    {
        [Required]
        public int DeliveryId { get; set; }

        [Required]
        public DeliveryStatus Status { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }
    }
}
