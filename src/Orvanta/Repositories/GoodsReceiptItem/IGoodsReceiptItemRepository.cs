using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface IGoodsReceiptItemRepository
    {
        Task<List<GoodsReceiptItem>> GetByGoodsReceiptIdAsync(int goodsReceiptId);
        Task<GoodsReceiptItem?> GetByIdAsync(int id);
        Task<decimal> GetTotalReceivedQuantityAsync(int purchaseOrderItemId);
        Task AddAsync(GoodsReceiptItem goodsReceiptItem);
        void Update(GoodsReceiptItem goodsReceiptItem);
        Task<bool> ExistsByIdAsync(int id);
    }
}