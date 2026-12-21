
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class GoodsReceiptItemRepository : IGoodsReceiptItemRepository
    {
        private readonly AppDbContext _context;

        public GoodsReceiptItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<GoodsReceiptItem>> GetByGoodsReceiptIdAsync(int goodsReceiptId)

        {
            return await _context.GoodsReceiptItems.AsNoTracking()
                .Include(gri => gri.Product).Include(gri => gri.PurchaseOrderItem).Where(gri => gri.GoodsReceiptId == goodsReceiptId)
                .ToListAsync();
        }

        public async Task<GoodsReceiptItem?> GetByIdAsync(int id)
        {
            return await _context.GoodsReceiptItems.FirstOrDefaultAsync(gri => gri.Id == id);

        }

        public async Task<decimal> GetTotalReceivedQuantityAsync(
            int purchaseOrderItemId)
        {
            return await _context.GoodsReceiptItems
                .Where(gri => gri.PurchaseOrderItemId == purchaseOrderItemId &&
                    gri.GoodsReceipt.Status == GoodsReceiptStatus.Approved).SumAsync(gri => (decimal?)gri.ReceivedQuantity) ?? 0m;
        }

        public async Task AddAsync(GoodsReceiptItem goodsReceiptItem)
        {
            await _context.GoodsReceiptItems.AddAsync(goodsReceiptItem);
        }

        public void Update(GoodsReceiptItem goodsReceiptItem)
        {
            _context.GoodsReceiptItems.Update(goodsReceiptItem);
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _context.GoodsReceiptItems.AnyAsync(gri => gri.Id == id);

        }
    }
}
