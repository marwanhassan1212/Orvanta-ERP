
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Warehouses
{
    public class WarehouseUpdateViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Code { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Location { get; set; }

        public bool IsActive { get; set; }
    }
}
