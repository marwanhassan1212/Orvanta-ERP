
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Customers
{
    public class CustomerUpdateViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        [StringLength(50)]
        public string? TaxNumber { get; set; }

        public bool IsActive { get; set; }
    }
}
