
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Purchasing;

namespace Orvanta.Services.Implementations
{
    public class GoodsReceiptService : IGoodsReceiptService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;

        public GoodsReceiptService(
            IUnitOfWork unitOfWork,
            AppDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        // Get Goods Receipts with filtering and pagination
        public async Task<GoodsReceiptIndexViewModel> GetAllAsync(
            GoodsReceiptIndexViewModel model)
        {
            model.PageNumber = Math.Max(model.PageNumber, 1);
            model.PageSize = model.PageSize <= 0
                ? 10
                : Math.Min(model.PageSize, 100);

            var result = await _unitOfWork.GoodsReceipts.GetAllAsync(
                model.SearchTerm,
                model.PurchaseOrderId,
                model.WarehouseId,
                model.Status,
                model.FromDate,
                model.ToDate,
                model.PageNumber,
                model.PageSize);

            model.TotalCount = result.TotalCount;

            model.GoodsReceipts = result.GoodsReceipts.Select(gr => new GoodsReceiptListViewModel
            {
                 Id = gr.Id,
                 ReceiptNumber = gr.ReceiptNumber,

                 PurchaseOrderNumber = gr.PurchaseOrder?.OrderNumber ?? "N/A",
                 SupplierName = gr.PurchaseOrder?.Supplier?.Name ?? "N/A",

                 WarehouseName = gr.Warehouse?.Name ?? "N/A",

                 ReceiptDate = gr.ReceiptDate,

                 ReceivedByName = gr.ReceivedByUser?.UserName ?? "Unknown",

                 Status = gr.Status,

                 ItemsCount = gr.Items?.Count ?? 0,

                 TotalReceivedQuantity = gr.Items?.Sum(i => i.ReceivedQuantity) ?? 0
             }).ToList();

            model.PurchaseOrders = await _context.PurchaseOrders
                .AsNoTracking()
                .Where(po =>
                    po.Status == PurchaseOrderStatus.Approved ||
                    po.Status == PurchaseOrderStatus.PartiallyReceived)
                .OrderByDescending(po => po.OrderDate)
                .Select(po => new SelectListItem
                {
                    Value = po.Id.ToString(),
                    Text = po.OrderNumber
                })
                .ToListAsync();

            model.Warehouses = await _context.Warehouses
                .AsNoTracking()
                .OrderBy(w => w.Name)
                .Select(w => new SelectListItem
                {
                    Value = w.Id.ToString(),
                    Text = w.Name
                })
                .ToListAsync();

            return model;
        }

        // Get Goods Receipt details
        public async Task<GoodsReceiptDetailsViewModel?> GetDetailsAsync(int id)
        {
            var receipt = await _unitOfWork.GoodsReceipts.GetDetailsAsync(id);

            if (receipt == null)
                return null;

            var items = new List<GoodsReceiptItemDetailsViewModel>();

            foreach (var item in receipt.Items)
            {
                var totalReceived =
                    await _unitOfWork.GoodsReceiptItems
                        .GetTotalReceivedQuantityAsync(item.PurchaseOrderItemId);

                // Exclude current receipt when calculating previous quantity
                var previouslyReceived = receipt.Status == GoodsReceiptStatus.Approved
                    ? totalReceived - item.ReceivedQuantity
                    : totalReceived;

                items.Add(new GoodsReceiptItemDetailsViewModel
                {
                    PurchaseOrderItemId = item.PurchaseOrderItemId,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    SKU = item.Product.SKU,
                    OrderedQuantity = item.PurchaseOrderItem.Quantity,
                    PreviouslyReceivedQuantity = previouslyReceived,
                    ReceivedQuantity = item.ReceivedQuantity,
                    RemainingQuantity = item.PurchaseOrderItem.Quantity
                        - previouslyReceived
                        - item.ReceivedQuantity,
                    Notes = item.Notes
                });
            }

            return new GoodsReceiptDetailsViewModel
            {
                Id = receipt.Id,
                ReceiptNumber = receipt.ReceiptNumber,
                PurchaseOrderNumber = receipt.PurchaseOrder.OrderNumber,
                SupplierName = receipt.PurchaseOrder.Supplier.Name,
                WarehouseName = receipt.Warehouse.Name,
                ReceiptDate = receipt.ReceiptDate,
                ReceivedByName = receipt.ReceivedByUser.UserName ?? "",
                CreatedAt = receipt.CreatedAt,
                Status = receipt.Status,
                ApprovedByName = receipt.ApprovedByUser?.UserName,
                ApprovedAt = receipt.ApprovedAt,
                RejectionReason = receipt.RejectionReason,
                Notes = receipt.Notes,
                TotalReceivedQuantity = receipt.Items.Sum(i => i.ReceivedQuantity),
                Items = items
            };
        }

        // Prepare Create ViewModel
        public async Task<GoodsReceiptCreateViewModel> GetCreateViewModelAsync()
        {
            var model = new GoodsReceiptCreateViewModel();

            model.PurchaseOrders = await _context.PurchaseOrders
                .AsNoTracking()
                .Where(po =>
                    po.Status == PurchaseOrderStatus.Approved ||
                    po.Status == PurchaseOrderStatus.PartiallyReceived)
                .OrderByDescending(po => po.OrderDate)
                .Select(po => new SelectListItem
                {
                    Value = po.Id.ToString(),
                    Text = po.OrderNumber
                })
                .ToListAsync();

            model.Warehouses = await _context.Warehouses
                .AsNoTracking()
                .OrderBy(w => w.Name)
                .Select(w => new SelectListItem
                {
                    Value = w.Id.ToString(),
                    Text = w.Name
                })
                .ToListAsync();

            return model;
        }

        // Get Purchase Order items and their remaining quantities
        public async Task<List<GoodsReceiptItemCreateViewModel>>
            GetPurchaseOrderItemsAsync(int purchaseOrderId)
        {
            var result = new List<GoodsReceiptItemCreateViewModel>();

            var purchaseOrder =
                await _unitOfWork.PurchaseOrders.GetByIdAsync(purchaseOrderId);

            if (purchaseOrder == null ||
                (purchaseOrder.Status != PurchaseOrderStatus.Approved &&
                 purchaseOrder.Status != PurchaseOrderStatus.PartiallyReceived))
            {
                return result;
            }

            var orderItems = await _unitOfWork.PurchaseOrderItems
                .GetByPurchaseOrderIdAsync(purchaseOrderId);

            foreach (var item in orderItems)
            {
                var previouslyReceived =
                    await _unitOfWork.GoodsReceiptItems
                        .GetTotalReceivedQuantityAsync(item.Id);

                var remaining = item.Quantity - previouslyReceived;

                if (remaining <= 0)
                    continue;

                result.Add(new GoodsReceiptItemCreateViewModel
                {
                    PurchaseOrderItemId = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    SKU = item.Product.SKU,
                    OrderedQuantity = item.Quantity,
                    PreviouslyReceivedQuantity = previouslyReceived,
                    RemainingQuantity = remaining,
                    ReceivedQuantity = 0
                });
            }

            return result;
        }

        // Create Goods Receipt
        public async Task<(bool Success, string Message)> CreateAsync(
            GoodsReceiptCreateViewModel model,
            string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return (false, "Invalid receiving user.");

            if (model.Items == null || !model.Items.Any())
                return (false, "Add at least one product to the receipt.");

            if (model.Items.GroupBy(i => i.PurchaseOrderItemId)
                .Any(g => g.Count() > 1))
            {
                return (false, "Duplicate purchase order items are not allowed.");
            }

            var purchaseOrder =
                await _unitOfWork.PurchaseOrders.GetByIdAsync(model.PurchaseOrderId);

            if (purchaseOrder == null)
                return (false, "Purchase Order was not found.");

            if (purchaseOrder.Status != PurchaseOrderStatus.Approved &&
                purchaseOrder.Status != PurchaseOrderStatus.PartiallyReceived)
            {
                return (false, "Only approved Purchase Orders can be received.");
            }

            var warehouseExists = await _context.Warehouses
                .AnyAsync(w => w.Id == model.WarehouseId);

            if (!warehouseExists)
                return (false, "Selected warehouse was not found.");

            var orderItems = await _unitOfWork.PurchaseOrderItems
                .GetByPurchaseOrderIdAsync(model.PurchaseOrderId);

            var receiptItems = new List<GoodsReceiptItem>();

            foreach (var input in model.Items)
            {
                if (input.ReceivedQuantity <= 0)
                    return (false, "Received quantity must be greater than zero.");

                var orderItem = orderItems.FirstOrDefault(i =>
                    i.Id == input.PurchaseOrderItemId);

                if (orderItem == null)
                    return (false, "Invalid Purchase Order item.");

                var previouslyReceived =
                    await _unitOfWork.GoodsReceiptItems
                        .GetTotalReceivedQuantityAsync(orderItem.Id);

                var remaining = orderItem.Quantity - previouslyReceived;

                if (input.ReceivedQuantity > remaining)
                {
                    return (false,
                        $"Received quantity for {orderItem.Product.Name} exceeds the remaining quantity ({remaining}).");
                }

                receiptItems.Add(new GoodsReceiptItem
                {
                    PurchaseOrderItemId = orderItem.Id,
                    ProductId = orderItem.ProductId,
                    ReceivedQuantity = input.ReceivedQuantity,
                    Notes = input.Notes?.Trim()
                });
            }

            var receiptNumber = await GenerateReceiptNumberAsync();

            var goodsReceipt = new GoodsReceipt
            {
                PurchaseOrderId = model.PurchaseOrderId,
                WarehouseId = model.WarehouseId,
                ReceiptNumber = receiptNumber,
                ReceiptDate = model.ReceiptDate,
                Notes = model.Notes?.Trim(),
                ReceivedByUserId = userId,
                CreatedAt = DateTime.UtcNow,
                Status = GoodsReceiptStatus.Pending,
                Items = receiptItems
            };

            await _unitOfWork.GoodsReceipts.AddAsync(goodsReceipt);

            await _unitOfWork.SaveChangesAsync();

            return (true, "Goods Receipt created successfully and is waiting for approval.");
        }

        // Approve Goods Receipt and update inventory

        public async Task<(bool Success, string Message)> ApproveAsync(
            int id,
            string userId,
            bool isAdmin)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return (false, "Invalid approving user.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var receipt = await _unitOfWork.GoodsReceipts.GetByIdAsync(id);

                if (receipt == null)
                    return (false, "Goods Receipt was not found.");

                if (receipt.Status != GoodsReceiptStatus.Pending)
                    return (false, "Only pending Goods Receipts can be approved.");

                // Maker-Checker: Admin is exempt.
                if (!isAdmin && receipt.ReceivedByUserId == userId)
                {
                    return (false,
                        "You cannot approve a goods receipt you created.");
                }

                var purchaseOrder =
                    await _unitOfWork.PurchaseOrders.GetByIdAsync(
                        receipt.PurchaseOrderId);

                if (purchaseOrder == null)
                    return (false, "Purchase Order was not found.");

                if (purchaseOrder.Status != PurchaseOrderStatus.Approved &&
                    purchaseOrder.Status != PurchaseOrderStatus.PartiallyReceived)
                {
                    return (false,
                        "Purchase Order is not available for receiving.");
                }

                var receiptItems =
                    await _unitOfWork.GoodsReceiptItems.GetByGoodsReceiptIdAsync(id);

                if (!receiptItems.Any())
                    return (false, "Goods Receipt has no items.");

                var orderItems =
                    await _unitOfWork.PurchaseOrderItems.GetByPurchaseOrderIdAsync(
                        receipt.PurchaseOrderId);

                // Validate receipt quantities before updating stock.
                foreach (var receiptItem in receiptItems)
                {
                    var orderItem = orderItems.FirstOrDefault(
                        i => i.Id == receiptItem.PurchaseOrderItemId);

                    if (orderItem == null ||
                        orderItem.ProductId != receiptItem.ProductId)
                    {
                        return (false,
                            "Invalid Purchase Order item in receipt.");
                    }

                    var previouslyReceived =
                        await _unitOfWork.GoodsReceiptItems
                            .GetTotalReceivedQuantityAsync(orderItem.Id);

                    var remaining = orderItem.Quantity - previouslyReceived;

                    if (receiptItem.ReceivedQuantity <= 0 ||
                        receiptItem.ReceivedQuantity > remaining)
                    {
                        return (false,
                            $"Invalid received quantity for {orderItem.Product.Name}.");
                    }
                }

                // Update stock and create inventory transactions.
                foreach (var receiptItem in receiptItems)
                {
                    var orderItem = orderItems.First(
                        i => i.Id == receiptItem.PurchaseOrderItemId);

                    var stock = await _unitOfWork.InventoryStocks
                        .GetByProductAndWarehouseAsync(
                            receiptItem.ProductId,
                            receipt.WarehouseId);

                    if (stock == null)
                    {
                        stock = new InventoryStock
                        {
                            ProductId = receiptItem.ProductId,
                            WarehouseId = receipt.WarehouseId,
                            QuantityOnHand = receiptItem.ReceivedQuantity,
                            QuantityReserved = 0,
                            LastUpdatedAt = DateTime.UtcNow
                        };

                        await _unitOfWork.InventoryStocks.AddAsync(stock);
                    }
                    else
                    {
                        stock.QuantityOnHand += receiptItem.ReceivedQuantity;
                        stock.LastUpdatedAt = DateTime.UtcNow;

                        _unitOfWork.InventoryStocks.Update(stock);
                    }

                    var inventoryTransaction = new InventoryTransaction
                    {
                        WarehouseId = receipt.WarehouseId,
                        ProductId = receiptItem.ProductId,
                        TransactionType = InventoryTransactionType.GoodsReceipt,
                        Quantity = receiptItem.ReceivedQuantity,
                        UnitCost = orderItem.UnitPrice,
                        ReferenceType = "GoodsReceipt",
                        ReferenceId = receipt.Id,
                        Notes = $"Goods Receipt {receipt.ReceiptNumber}",
                        CreatedByUserId = userId,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _unitOfWork.InventoryTransactions.AddAsync(inventoryTransaction);

                }

                // Update Goods Receipt approval information.
                receipt.Status = GoodsReceiptStatus.Approved;
                receipt.ApprovedByUserId = userId;
                receipt.ApprovedAt = DateTime.UtcNow;

                _unitOfWork.GoodsReceipts.Update(receipt);

                // Calculate Purchase Order status.
                bool allReceived = true;
                bool anyReceived = false;

                foreach (var orderItem in orderItems)
                {
                    var previouslyReceived =
                        await _unitOfWork.GoodsReceiptItems.GetTotalReceivedQuantityAsync(orderItem.Id);


                    var currentReceiptQuantity = receiptItems.Where(i => i.PurchaseOrderItemId == orderItem.Id)
                        .Sum(i => i.ReceivedQuantity);


                    var totalReceived = previouslyReceived + currentReceiptQuantity;


                    if (totalReceived > 0)
                        anyReceived = true;

                    if (totalReceived < orderItem.Quantity)
                        allReceived = false;
                }

                purchaseOrder.Status = allReceived
                    ? PurchaseOrderStatus.Received
                    : anyReceived
                        ? PurchaseOrderStatus.PartiallyReceived
                        : PurchaseOrderStatus.Approved;

                _unitOfWork.PurchaseOrders.Update(purchaseOrder);
                await _unitOfWork.SaveChangesAsync();
                await transaction.CommitAsync();
                return (true, "Goods Receipt approved and inventory updated successfully.");

            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();

                return (false, "Inventory was modified by another user. Please try again.");

            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                return (false, "An error occurred while approving the Goods Receipt.");

            }
        }


        // Reject Goods Receipt

        public async Task<(bool Success, string Message)> RejectAsync(GoodsReceiptRejectViewModel model,
            string userId, bool isAdmin)

        {
            if (string.IsNullOrWhiteSpace(userId))
                return (false, "Invalid rejecting user.");

            if (string.IsNullOrWhiteSpace(model.RejectionReason))
                return (false, "Rejection reason is required.");

            var receipt = await _unitOfWork.GoodsReceipts
                .GetByIdAsync(model.GoodsReceiptId);

            if (receipt == null)
                return (false, "Goods Receipt was not found.");

            if (receipt.Status != GoodsReceiptStatus.Pending)
                return (false, "Only pending Goods Receipts can be rejected.");

            // Maker-Checker: Admin is exempt.
            if (!isAdmin && receipt.ReceivedByUserId == userId)
            {
                return (false, "You cannot reject a goods receipt you created.");

            }

            receipt.Status = GoodsReceiptStatus.Rejected;
            receipt.RejectionReason = model.RejectionReason.Trim();
            _unitOfWork.GoodsReceipts.Update(receipt);
            await _unitOfWork.SaveChangesAsync();
            return (true, "Goods Receipt rejected successfully.");
        }


        // Generate unique Receipt Number
        private async Task<string> GenerateReceiptNumberAsync()
        {
            string receiptNumber;
            do
            {
                receiptNumber =
                    $"GR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

            } while (await _unitOfWork.GoodsReceipts
                .ExistsByReceiptNumberAsync(receiptNumber));

            return receiptNumber;
        }
    }
}
