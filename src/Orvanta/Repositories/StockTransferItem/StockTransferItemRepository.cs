
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class StockTransferItemRepository : IStockTransferItemRepository
    {
        private readonly AppDbContext _db;

        public StockTransferItemRepository(AppDbContext db)
        {
            _db = db;
        }

        // Get All Items For A Specific Transfer
        public async Task<IEnumerable<StockTransferItem>> GetByTransferIdAsync(int transferId)

        {
            return await _db.StockTransferItems.AsNoTracking()
                .Include(x => x.Product).Where(x => x.StockTransferId == transferId).OrderBy(x => x.Product.Name)
                .ToListAsync();
        }

        // Get Item By Id
        public async Task<StockTransferItem?> GetByIdAsync(int id)
        {
            return await _db.StockTransferItems.Include(x => x.Product).FirstOrDefaultAsync(x => x.Id == id);
        }

        // Add Transfer Item
        public async Task AddAsync(StockTransferItem item)
        {
            await _db.StockTransferItems.AddAsync(item);
        }

        // Add Multiple Transfer Items
        public async Task AddRangeAsync(IEnumerable<StockTransferItem> items)
        {
            await _db.StockTransferItems.AddRangeAsync(items);
        }
    }
}
