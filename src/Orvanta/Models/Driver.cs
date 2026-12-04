namespace Orvanta.Models.Entities
{
    public class Driver
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public DateTime? LicenseExpiryDate { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

    }
}