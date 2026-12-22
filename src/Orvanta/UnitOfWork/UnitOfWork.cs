
using Orvanta.Data;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;

        public IProductRepository Products { get; }
        public ICategoryRepository Categories { get; }
        public ICustomerRepository Customers { get; }
        public ISupplierRepository Suppliers { get; }
        public IWarehouseRepository Warehouses { get; }
        public IEmployeeRepository Employees { get; }
        public IInventoryStockRepository InventoryStocks { get; }
        public IInventoryTransactionRepository InventoryTransactions { get; }
        public IStockTransferRepository StockTransfers { get; }
        public IStockTransferItemRepository StockTransferItems { get; }
        public IInventoryAdjustmentRepository InventoryAdjustments { get; }
        public IInventoryAdjustmentItemRepository InventoryAdjustmentItems { get; }
        public IAuditLogRepository AuditLogs { get; }
        public IPurchaseOrderRepository PurchaseOrders { get; }
        public IPurchaseOrderItemRepository PurchaseOrderItems { get; }
        public IGoodsReceiptRepository GoodsReceipts { get; }
        public IGoodsReceiptItemRepository GoodsReceiptItems { get; }
        public IPurchaseInvoiceRepository PurchaseInvoices { get; }
        public ISalesOrderRepository SalesOrders { get; }
        public ISalesOrderItemRepository SalesOrderItems { get; }
        public ISalesInvoiceRepository SalesInvoices { get; }
        public ISalesInvoiceItemRepository SalesInvoiceItems { get; }
        public IDeliveryRepository Deliveries { get; }
        public IDeliveryItemRepository DeliveryItems { get; }

        public UnitOfWork(AppDbContext db,
            ICategoryRepository categoryRepository,
            IProductRepository productRepository,
            ICustomerRepository customerRepository,
            ISupplierRepository supplierRepository,
            IWarehouseRepository warehouseRepository,
            IEmployeeRepository employeeRepository,
            IInventoryStockRepository inventoryStockRepository,
            IInventoryTransactionRepository inventoryTransactionRepository,
            IStockTransferRepository stockTransferRepository,
            IStockTransferItemRepository stockTransferItemRepository,
            IInventoryAdjustmentRepository inventoryAdjustmentRepository,
            IInventoryAdjustmentItemRepository inventoryAdjustmentItemRepository,
            IAuditLogRepository auditLogs,
            IPurchaseOrderRepository purchaseOrders,
            IPurchaseOrderItemRepository purchaseOrderItems,
            IGoodsReceiptRepository goodsReceipts,
            IGoodsReceiptItemRepository goodsReceiptItems,
            IPurchaseInvoiceRepository purchaseInvoices,
            ISalesOrderRepository salesOrders,
            ISalesOrderItemRepository salesOrderItems,
            ISalesInvoiceRepository salesInvoices,
            ISalesInvoiceItemRepository salesInvoiceItems,
            IDeliveryRepository deliveries,
            IDeliveryItemRepository deliveryItems)
        {
            _db = db;
            Categories = categoryRepository;
            Products = productRepository;
            Customers = customerRepository;
            Suppliers = supplierRepository;
            Warehouses = warehouseRepository;
            Employees = employeeRepository;
            InventoryStocks = inventoryStockRepository;
            InventoryTransactions = inventoryTransactionRepository;
            StockTransfers = stockTransferRepository;
            StockTransferItems = stockTransferItemRepository;
            InventoryAdjustments = inventoryAdjustmentRepository;
            InventoryAdjustmentItems = inventoryAdjustmentItemRepository;
            AuditLogs = auditLogs;
            PurchaseOrders = purchaseOrders;
            PurchaseOrderItems = purchaseOrderItems;
            GoodsReceipts = goodsReceipts;
            GoodsReceiptItems = goodsReceiptItems;
            PurchaseInvoices = purchaseInvoices;
            SalesOrders = salesOrders;
            SalesOrderItems = salesOrderItems;
            SalesInvoices = salesInvoices;
            SalesInvoiceItems = salesInvoiceItems;
            Deliveries = deliveries;
            DeliveryItems = deliveryItems;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }

        public int SaveChanges()
        {
            return _db.SaveChanges();
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
