using Orvanta.Models;
using Orvanta.Models.Enums;

namespace Orvanta.Repositories.Interfaces
{
    public interface IGoodsReceiptRepository
    {
        Task<(List<GoodsReceipt> GoodsReceipts, int TotalCount)> GetAllAsync(string? searchTerm,
            int? purchaseOrderId, int? warehouseId, GoodsReceiptStatus? status, DateTime? fromDate,
            DateTime? toDate, int pageNumber, int pageSize);
        Task<GoodsReceipt?> GetByIdAsync(int id);
        Task<GoodsReceipt?> GetDetailsAsync(int id);
        Task<GoodsReceipt?> GetByReceiptNumberAsync(string receiptNumber);
        Task<bool> ExistsByReceiptNumberAsync(string receiptNumber);
        Task AddAsync(GoodsReceipt goodsReceipt);
        void Update(GoodsReceipt goodsReceipt);
        Task<bool> ExistsByIdAsync(int id);
    }
}