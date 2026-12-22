using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Orvanta.Models;


namespace Orvanta.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
     

        }
        // Business Parties    
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Customer> Customers { get; set; }

        // Product Management
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        // Purchasing
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
        public DbSet<GoodsReceipt> GoodsReceipts { get; set; }
        public DbSet<GoodsReceiptItem> GoodsReceiptItems { get; set; }
        public DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }
        public DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; }

        // Inventory
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<InventoryStock> InventoryStocks { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<StockTransfer> StockTransfers { get; set; }
        public DbSet<StockTransferItem> StockTransferItems { get; set; }
        public DbSet<InventoryAdjustment> InventoryAdjustments { get; set; }
        public DbSet<InventoryAdjustmentItem> InventoryAdjustmentItems { get; set; }
        public DbSet<InventoryAdjustmentApprovalHistory> InventoryAdjustmentApprovalHistories { get; set; }

        // Sales
        public DbSet<SalesOrder> SalesOrders { get; set; }
        public DbSet<SalesOrderItem> SalesOrderItems { get; set; }
        public DbSet<SalesInvoice> SalesInvoices { get; set; }
        public DbSet<SalesInvoiceItem> SalesInvoiceItems { get; set; }
        public DbSet<SalesOrderReservation> SalesOrderReservations { get; set; }

        // Delivery
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<DeliveryItem> DeliveryItems { get; set; }


        // Financial Management
        public DbSet<SupplierPayment> SupplierPayments { get; set; }
        public DbSet<CustomerCollection> CustomerCollections { get; set; }
        public DbSet<SupplierPaymentAllocation> SupplierPaymentAllocations { get; set; }
        public DbSet<CustomerPaymentAllocation> CustomerPaymentAllocations { get; set; }
        public DbSet<Expense> Expenses { get; set; }

        // Audit and Approval
        public DbSet<InvoiceApprovalHistory> InvoiceApprovalHistories { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        // Notifications
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
    
    
}
