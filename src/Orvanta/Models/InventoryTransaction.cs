using Orvanta.Models.Enums;

namespace Orvanta.Models.Entities
{
    public class InventoryTransaction
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public int ProductId { get; set; }
        public InventoryTransactionType TransactionType { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public string? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        public string? Notes { get; set; }
        public string CreatedByUserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public Warehouse Warehouse { get; set; } = null!;
        public Product Product { get; set; } = null!;
        public ApplicationUser CreatedByUser { get; set; } = null!;
    }
}