
namespace Orvanta.Authorization
{
    public static class OrvantaPolicies
    {
        // Dashboard & Employees
        public const string DashboardView = "DashboardView";
        public const string EmployeeManagement = "EmployeeManagement";

        // Master Data
        public const string CategoriesProductsManage = "CategoriesProductsManage";
        public const string CategoriesProductsView = "CategoriesProductsView";

        public const string CustomersManage = "CustomersManage";
        public const string CustomersView = "CustomersView";

        public const string SuppliersManage = "SuppliersManage";
        public const string SuppliersView = "SuppliersView";

        public const string WarehousesManage = "WarehousesManage";
        public const string WarehousesView = "WarehousesView";

        // Inventory
        public const string StockOverviewView = "StockOverviewView";
        public const string StockTransactionsManage = "StockTransactionsManage";
        public const string StockTransactionsView = "StockTransactionsView";

        public const string StockTransfersManage = "StockTransfersManage";
        public const string StockTransfersApprove = "StockTransfersApprove";
        public const string StockTransfersView = "StockTransfersView";

        public const string StockAdjustmentsCreate = "StockAdjustmentsCreate";
        public const string StockAdjustmentsApprove = "StockAdjustmentsApprove";
        public const string StockAdjustmentsView = "StockAdjustmentsView";

        // Purchasing
        public const string PurchaseOrdersManage = "PurchaseOrdersManage";
        public const string PurchaseOrdersView = "PurchaseOrdersView";

        public const string GoodsReceiptsManage = "GoodsReceiptsManage";
        public const string GoodsReceiptsView = "GoodsReceiptsView";

        public const string PurchaseInvoicesManage = "PurchaseInvoicesManage";
        public const string PurchaseInvoicesApprove = "PurchaseInvoicesApprove";

        // Sales
        public const string SalesOrdersManage = "SalesOrdersManage";
        public const string SalesOrdersView = "SalesOrdersView";

        public const string SalesInvoicesDraftManage = "SalesInvoicesDraftManage";
        public const string SalesInvoicesApprove = "SalesInvoicesApprove";

        // Deliveries
        public const string DeliveriesManage = "DeliveriesManage";
        public const string DeliveriesView = "DeliveriesView";
        public const string AssignedDeliveriesManage = "AssignedDeliveriesManage";

        // Finance
        public const string SupplierPaymentsManage = "SupplierPaymentsManage";
        public const string SupplierPaymentsView = "SupplierPaymentsView";

        public const string CustomerCollectionsManage = "CustomerCollectionsManage";
        public const string CustomerCollectionsView = "CustomerCollectionsView";

        public const string PaymentAllocationsManage = "PaymentAllocationsManage";
        public const string PaymentAllocationsView = "PaymentAllocationsView";

        public const string ExpensesManage = "ExpensesManage";
        public const string ExpensesApprove = "ExpensesApprove";

        // System
        public const string ApprovalHistoryView = "ApprovalHistoryView";
        public const string ApprovalHistoryOwn = "ApprovalHistoryOwn";

        public const string NotificationsOwn = "NotificationsOwn";

        public const string AuditLogsView = "AuditLogsView";
    }
}
