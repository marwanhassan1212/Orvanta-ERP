
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class GoodsReceiptRepository : IGoodsReceiptRepository
    {
        private readonly AppDbContext _context;

        public GoodsReceiptRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(List<GoodsReceipt> GoodsReceipts, int TotalCount)> GetAllAsync(string? searchTerm,
           int? purchaseOrderId, int? warehouseId, GoodsReceiptStatus? status, DateTime? fromDate,
           DateTime? toDate, int pageNumber, int pageSize)
        {
            var query = _context.GoodsReceipts
                .AsNoTracking()
                .Include(gr => gr.PurchaseOrder)
                    .ThenInclude(po => po.Supplier)
                .Include(gr => gr.Warehouse)
                .Include(gr => gr.ReceivedByUser)
                .Include(gr => gr.Items)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(gr =>
                    gr.ReceiptNumber.Contains(searchTerm) ||
                    gr.PurchaseOrder.OrderNumber.Contains(searchTerm));
            }

            if (purchaseOrderId.HasValue)
            {
                query = query.Where(gr => gr.PurchaseOrderId == purchaseOrderId.Value);
            }

            if (warehouseId.HasValue)
            {
                query = query.Where(gr => gr.WarehouseId == warehouseId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(gr => gr.Status == status.Value);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(gr => gr.ReceiptDate >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                query = query.Where(gr => gr.ReceiptDate < toDate.Value.Date.AddDays(1));
            }

            var totalCount = await query.CountAsync();

            var goodsReceipts = await query
                .OrderByDescending(gr => gr.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (goodsReceipts, totalCount);
        }

        public async Task<GoodsReceipt?> GetByIdAsync(int id)
        {
            return await _context.GoodsReceipts.FirstOrDefaultAsync(gr => gr.Id == id);

        }

        public async Task<GoodsReceipt?> GetDetailsAsync(int id)
        {
            return await _context.GoodsReceipts
                .AsNoTracking()
                .Include(gr => gr.PurchaseOrder)
                    .ThenInclude(po => po.Supplier)
                .Include(gr => gr.Warehouse)
                .Include(gr => gr.ReceivedByUser)
                .Include(gr => gr.ApprovedByUser)
                .Include(gr => gr.Items)
                    .ThenInclude(gri => gri.Product)
                .Include(gr => gr.Items)
                    .ThenInclude(gri => gri.PurchaseOrderItem)
                .FirstOrDefaultAsync(gr => gr.Id == id);
        }

        public async Task<GoodsReceipt?> GetByReceiptNumberAsync(string receiptNumber)
        {
            return await _context.GoodsReceipts.FirstOrDefaultAsync(gr => gr.ReceiptNumber == receiptNumber);
        }

        public async Task<bool> ExistsByReceiptNumberAsync(string receiptNumber)
        {
            return await _context.GoodsReceipts.AnyAsync(gr => gr.ReceiptNumber == receiptNumber);

        }

        public async Task AddAsync(GoodsReceipt goodsReceipt)
        {
            await _context.GoodsReceipts.AddAsync(goodsReceipt);
        }

        public void Update(GoodsReceipt goodsReceipt)
        {
            _context.GoodsReceipts.Update(goodsReceipt);
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _context.GoodsReceipts
                .AnyAsync(gr => gr.Id == id);
        }
    }
}
