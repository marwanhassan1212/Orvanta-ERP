
namespace Orvanta.ViewModels.Inventory
{
    public class InventoryStockFilterViewModel
    {
        public string? SearchTerm { get; set; }
        public int? WarehouseId { get; set; }
        public int? ProductId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
