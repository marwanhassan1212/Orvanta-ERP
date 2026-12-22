
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class DeliveryRepository : IDeliveryRepository
    {
        private readonly AppDbContext _context;

        public DeliveryRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<Delivery> GetAll()
        {
            return _context.Deliveries
                .AsNoTracking()
                .Include(d => d.SalesOrder)
                    .ThenInclude(so => so.Customer)
                .Include(d => d.Warehouse)
                .Include(d => d.Driver)
                    .ThenInclude(d => d.User);
        }

        public async Task<Delivery?> GetByIdAsync(int id)
        {
            return await _context.Deliveries.FirstOrDefaultAsync(d => d.Id == id);

        }

        public async Task<Delivery?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Deliveries
                .Include(d => d.SalesOrder)
                    .ThenInclude(so => so.Customer)
                .Include(d => d.Warehouse)
                .Include(d => d.Driver)
                    .ThenInclude(d => d.User)
                .Include(d => d.Items)
                    .ThenInclude(item => item.Product)
                .Include(d => d.Items)
                    .ThenInclude(item => item.SalesOrderItem)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Delivery?> GetByDeliveryNumberAsync(string deliveryNumber)
        {
            return await _context.Deliveries.FirstOrDefaultAsync(d => d.DeliveryNumber == deliveryNumber);
        }

        public async Task<bool> ExistsForSalesOrderAsync(int salesOrderId)
        {
            return await _context.Deliveries.AnyAsync(d => d.SalesOrderId == salesOrderId);
        }
    }
}
