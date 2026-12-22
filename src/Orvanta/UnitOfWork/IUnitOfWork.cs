
namespace Orvanta.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Categories { get; }
        IProductRepository Products { get; }
        ICustomerRepository Customers { get; }
        ISupplierRepository Suppliers { get; }
        IWarehouseRepository Warehouses { get; }
        IEmployeeRepository Employees { get; }
        IInventoryStockRepository InventoryStocks { get; }
        IInventoryTransactionRepository InventoryTransactions { get; }
        IStockTransferRepository StockTransfers { get; }
        IStockTransferItemRepository StockTransferItems { get; }
        IInventoryAdjustmentRepository InventoryAdjustments { get; }
        IInventoryAdjustmentItemRepository InventoryAdjustmentItems { get; }
        IAuditLogRepository AuditLogs { get; }
        IPurchaseOrderRepository PurchaseOrders { get; }
        IPurchaseOrderItemRepository PurchaseOrderItems { get; }
        IGoodsReceiptRepository GoodsReceipts { get; }
        IGoodsReceiptItemRepository GoodsReceiptItems { get; }
        IPurchaseInvoiceRepository PurchaseInvoices { get; }
        ISalesOrderRepository SalesOrders { get; }
        ISalesOrderItemRepository SalesOrderItems { get; }
        ISalesInvoiceRepository SalesInvoices { get; }
        ISalesInvoiceItemRepository SalesInvoiceItems { get; }
        IDeliveryRepository Deliveries { get; }
        IDeliveryItemRepository DeliveryItems { get; }
        Task<int> SaveChangesAsync();

        int SaveChanges();
    }
}
