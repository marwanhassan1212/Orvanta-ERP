using Microsoft.AspNetCore.Identity;
using Orvanta.Models.Entities;

namespace Orvanta.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public ICollection<GoodsReceipt> GoodsReceipts { get; set; } = new List<GoodsReceipt>();
        public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
        public ICollection<PurchaseInvoice> CreatedPurchaseInvoices { get; set; } = new List<PurchaseInvoice>();
        public ICollection<PurchaseInvoice> ApprovedPurchaseInvoices { get; set; } = new List<PurchaseInvoice>();
        public ICollection<StockTransfer> CreatedStockTransfers { get; set; } = new List<StockTransfer>();
        public ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();
        public ICollection<InventoryAdjustment> InventoryAdjustments { get; set; } = new List<InventoryAdjustment>();
        public ICollection<StockTransfer> ApprovedStockTransfers { get; set; } = new List<StockTransfer>();
        public ICollection<InventoryAdjustment> ApprovedInventoryAdjustments { get; set; } = new List<InventoryAdjustment>();
        public ICollection<SalesOrder> CreatedSalesOrders { get; set; } = new List<SalesOrder>();
        public ICollection<SalesOrder> ApprovedSalesOrders { get; set; } = new List<SalesOrder>();
        public ICollection<SalesInvoice> CreatedSalesInvoices { get; set; } = new List<SalesInvoice>();
        public ICollection<SalesInvoice> ApprovedSalesInvoices { get; set; } = new List<SalesInvoice>();
        public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
        public ICollection<CustomerCollection> CustomerCollections { get; set; } = new List<CustomerCollection>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
        public ICollection<Notification> SentNotifications { get; set; } = new List<Notification>();
        public ICollection<InvoiceApprovalHistory> InvoiceApprovalHistories { get; set; } = new List<InvoiceApprovalHistory>();
        public ICollection<SupplierPayment> SupplierPayments { get; set; } = new List<SupplierPayment>();
        public ICollection<Expense> ExpenseApprovals { get; set; } = new List<Expense>();
    }


}

