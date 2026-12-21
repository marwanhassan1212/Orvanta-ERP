
using Microsoft.AspNetCore.Mvc.Rendering;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Purchasing;

namespace Orvanta.Services.Implementations
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PurchaseOrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get All Purchase Orders
        public async Task<PurchaseOrderIndexViewModel> GetAllAsync(PurchaseOrderIndexViewModel model)
        {
            model.PageNumber = Math.Max(1, model.PageNumber);
            model.PageSize = Math.Clamp(model.PageSize, 1, 100);

            var result = await _unitOfWork.PurchaseOrders.GetAllAsync(
                model.SearchTerm,
                model.SupplierId,
                model.Status,
                model.FromDate,
                model.ToDate,
                model.PageNumber,
                model.PageSize);

            model.PurchaseOrders = result.PurchaseOrders.Select(po => new PurchaseOrderListViewModel
            {
                    Id = po.Id,
                    OrderNumber = po.OrderNumber,
                    SupplierName = po.Supplier.Name,
                    OrderDate = po.OrderDate,
                    ExpectedDeliveryDate = po.ExpectedDeliveryDate,
                    Status = po.Status,
                    ItemsCount = po.Items?.Count ?? 0,
                    TotalAmount = po.Items?.Sum(item => item.LineTotal) ?? 0
                }).ToList();

            model.TotalCount = result.TotalCount;

            model.Statuses = Enum.GetValues<PurchaseOrderStatus>()
                .Select(status => new SelectListItem
                {
                    Value = status.ToString(),
                    Text = status.ToString()
                }).ToList();

            return model;
        }

        // Get Purchase Order Details
        public async Task<PurchaseOrderDetailsViewModel?> GetDetailsAsync(int id)
        {
            var purchaseOrder = await _unitOfWork.PurchaseOrders.GetByIdAsync(id);


            if (purchaseOrder == null)
                return null;

            var items = purchaseOrder.Items.Select(item => new PurchaseOrderItemDetailsViewModel
            {
                    Id = item.Id,
                    ProductName = item.Product.Name,
                    SKU = item.Product.SKU,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Discount = item.Discount,
                    LineTotal = item.LineTotal
                }).ToList();

            return new PurchaseOrderDetailsViewModel
            {
                Id = purchaseOrder.Id,
                OrderNumber = purchaseOrder.OrderNumber,
                SupplierName = purchaseOrder.Supplier.Name,
                OrderDate = purchaseOrder.OrderDate,
                ExpectedDeliveryDate = purchaseOrder.ExpectedDeliveryDate,
                Status = purchaseOrder.Status,
                CreatedBy = purchaseOrder.CreatedByUser?.UserName ?? "Unknown",
                CreatedAt = purchaseOrder.CreatedAt,
                Notes = purchaseOrder.Notes,
                Items = items,
                SubTotal = items.Sum(item =>
                    item.Quantity * item.UnitPrice),
                TotalDiscount = items.Sum(item => item.Discount),
                TotalAmount = items.Sum(item => item.LineTotal)
            };
        }

        // Prepare Create ViewModel
        public async Task<PurchaseOrderCreateViewModel> GetCreateViewModelAsync()
        {
            var model = new PurchaseOrderCreateViewModel
            {
                OrderDate = DateTime.Today
            };

            await LoadCreateDropdownsAsync(model);
            return model;
        }

        // Create Purchase Order
        public async Task<bool> CreateAsync(PurchaseOrderCreateViewModel model, string createdByUserId)
        {
            if (string.IsNullOrWhiteSpace(createdByUserId))
                return false;

            if (!await ValidateOrderAsync(model.SupplierId,
                    model.OrderDate, model.ExpectedDeliveryDate, model.Items))
                return false;

            var purchaseOrder = new PurchaseOrder
            {
                SupplierId = model.SupplierId,
                OrderNumber = await GenerateOrderNumberAsync(),
                OrderDate = model.OrderDate,
                ExpectedDeliveryDate = model.ExpectedDeliveryDate,
                Notes = model.Notes?.Trim(),
                Status = PurchaseOrderStatus.Draft,
                CreatedByUserId = createdByUserId,
                CreatedAt = DateTime.UtcNow,
                Items = new List<PurchaseOrderItem>()
            };

            foreach (var input in model.Items)
            {
                var lineTotal = (input.Quantity * input.UnitPrice) - input.Discount;
                purchaseOrder.Items.Add(new PurchaseOrderItem
                {
                    ProductId = input.ProductId,
                    Quantity = input.Quantity,
                    UnitPrice = input.UnitPrice,
                    Discount = input.Discount,
                    LineTotal = lineTotal
                });
            }

            await _unitOfWork.PurchaseOrders.AddAsync(purchaseOrder);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Prepare Edit ViewModel
        public async Task<PurchaseOrderEditViewModel?> GetEditViewModelAsync(int id)
        {
            var purchaseOrder = await _unitOfWork.PurchaseOrders.GetByIdAsync(id);
            if (purchaseOrder == null || purchaseOrder.Status != PurchaseOrderStatus.Draft)
                return null;

            var model = new PurchaseOrderEditViewModel
            {
                Id = purchaseOrder.Id,
                SupplierId = purchaseOrder.SupplierId,
                OrderDate = purchaseOrder.OrderDate,
                ExpectedDeliveryDate = purchaseOrder.ExpectedDeliveryDate,
                Notes = purchaseOrder.Notes,
                Items = purchaseOrder.Items.Select(item => new PurchaseOrderItemInputViewModel
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    SKU = item.Product.SKU,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Discount = item.Discount
                }).ToList()
            };

            await LoadEditDropdownsAsync(model);

            return model;
        }

        // Update Purchase Order
        public async Task<bool> UpdateAsync(PurchaseOrderEditViewModel model)
        {
            var purchaseOrder = await _unitOfWork.PurchaseOrders.GetByIdAsync(model.Id);


            if (purchaseOrder == null || (purchaseOrder.Status != PurchaseOrderStatus.Draft &&
            purchaseOrder.Status != PurchaseOrderStatus.Rejected))
            {
                return false;
            }

            if (!await ValidateOrderAsync(
                    model.SupplierId,
                    model.OrderDate,
                    model.ExpectedDeliveryDate,
                    model.Items))
                return false;

            // Validate Submitted Item IDs
            var existingItemIds = purchaseOrder.Items.Select(item => item.Id).ToHashSet();
            var submittedItemIds = model.Items.Where(item => item.Id.HasValue).Select(item => item.Id!.Value).ToList();

            if (submittedItemIds.Distinct().Count() != submittedItemIds.Count)
                return false;

            if (submittedItemIds.Any(id => !existingItemIds.Contains(id)))
                return false;

            purchaseOrder.SupplierId = model.SupplierId;
            purchaseOrder.OrderDate = model.OrderDate;
            purchaseOrder.ExpectedDeliveryDate = model.ExpectedDeliveryDate;
            purchaseOrder.Notes = model.Notes?.Trim();

            // Remove Deleted Items
            var itemsToRemove = purchaseOrder.Items.Where(item => !submittedItemIds.Contains(item.Id))
                .ToList();

            foreach (var item in itemsToRemove)
            {
                purchaseOrder.Items.Remove(item);
            }

            // Add Or Update Items
            foreach (var input in model.Items)
            {
                var lineTotal = (input.Quantity * input.UnitPrice) - input.Discount;
                if (input.Id.HasValue)
                {
                    var existingItem = purchaseOrder.Items.First(item => item.Id == input.Id.Value);
                    existingItem.ProductId = input.ProductId;
                    existingItem.Quantity = input.Quantity;
                    existingItem.UnitPrice = input.UnitPrice;
                    existingItem.Discount = input.Discount;
                    existingItem.LineTotal = lineTotal;
                }
                else
                {
                    purchaseOrder.Items.Add(new PurchaseOrderItem
                    {
                        ProductId = input.ProductId,
                        Quantity = input.Quantity,
                        UnitPrice = input.UnitPrice,
                        Discount = input.Discount,
                        LineTotal = lineTotal
                    });
                }
            }

            _unitOfWork.PurchaseOrders.Update(purchaseOrder);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Validate Purchase Order
        private async Task<bool> ValidateOrderAsync(int supplierId,
            DateTime orderDate, DateTime? expectedDeliveryDate, List<PurchaseOrderItemInputViewModel> items)
        {
            // Supplier validation will be connected
            // after checking the existing Supplier Repository.

            var supplier = await _unitOfWork.Suppliers.GetByIdAsync(supplierId);

            if (supplier == null || !supplier.IsActive)
                return false;

            if (orderDate == default)
                return false;

            if (expectedDeliveryDate.HasValue &&
                expectedDeliveryDate.Value.Date < orderDate.Date)
                return false;

            if (items == null || items.Count == 0)
                return false;

            foreach (var item in items)
            {
                if (item.ProductId <= 0 ||
                    item.Quantity <= 0 ||
                    item.UnitPrice <= 0 ||
                    item.Discount < 0)
                    return false;

                if (item.Discount > item.Quantity * item.UnitPrice)
                    return false;

                if (!await _unitOfWork.Products.ExistsByIdAsync(item.ProductId))
                    return false;
            }

            return true;
        }

        // Generate Purchase Order Number
        private async Task<string> GenerateOrderNumberAsync()
        {
            var result = await _unitOfWork.PurchaseOrders.GetAllAsync(null, null, null, null, null, 1, 1);
            var nextNumber = result.TotalCount + 1;
            string orderNumber;
            do
            {
                orderNumber = $"PO-{nextNumber:D6}";
                nextNumber++;
            }
            while (await _unitOfWork.PurchaseOrders.ExistsByOrderNumberAsync(orderNumber));
            return orderNumber;
        }

        // Load Create Dropdowns
        private async Task LoadCreateDropdownsAsync(PurchaseOrderCreateViewModel model)
        {
            var products = await _unitOfWork.Products.GetAllForDropdownAsync();

            model.Products = products.Select(product =>
                new SelectListItem
                {
                    Value = product.Id.ToString(),
                    Text = $"{product.Name} ({product.SKU})"
                }).ToList();
        }

        // Load Edit Dropdowns
        private async Task LoadEditDropdownsAsync(PurchaseOrderEditViewModel model)
        {
            var products = await _unitOfWork.Products.GetAllForDropdownAsync();

            model.Products = products.Select(product =>
                new SelectListItem
                {
                    Value = product.Id.ToString(),
                    Text = $"{product.Name} ({product.SKU})"
                }).ToList();

            var suppliers = await _unitOfWork.Suppliers.GetAllForDropdownAsync();

            model.Suppliers = suppliers.Select(supplier =>
                new SelectListItem
                {
                    Value = supplier.Id.ToString(),
                    Text = supplier.Name
                }).ToList();
        }

        // Search Products For Purchase Order
        public async Task<IEnumerable<PurchaseProductSearchViewModel>> SearchProductsAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Enumerable.Empty<PurchaseProductSearchViewModel>();

            var products = await _unitOfWork.Products.SearchForPurchaseAsync(term);
            return products.Select(product => new PurchaseProductSearchViewModel
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                CostPrice = product.CostPrice
            }).ToList();
        }

        // Search Suppliers For Purchase Order
        public async Task<IEnumerable<PurchaseSupplierSearchViewModel>> SearchSuppliersAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Enumerable.Empty<PurchaseSupplierSearchViewModel>();

            var suppliers = await _unitOfWork.Suppliers.SearchForPurchaseAsync(term);

            return suppliers.Select(supplier => new PurchaseSupplierSearchViewModel
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Email = supplier.Email,
                Phone = supplier.Phone
            }).ToList();
        }

        // Submit Purchase Order For Approval
        public async Task<bool> SubmitAsync(int id, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return false;

            var purchaseOrder = await _unitOfWork.PurchaseOrders.GetByIdAsync(id);

            if (purchaseOrder == null)
                return false;

            // Only the creator can submit their own Draft
            if (purchaseOrder.CreatedByUserId != userId)
                return false;

            if (purchaseOrder.Status != PurchaseOrderStatus.Draft)
                return false;

            if (purchaseOrder.Items == null || !purchaseOrder.Items.Any())
                return false;

            purchaseOrder.Status = PurchaseOrderStatus.Submitted;
           _unitOfWork.PurchaseOrders.Update(purchaseOrder);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Approve Purchase Order
        public async Task<bool> ApproveAsync(int id, string approverUserId)
        {
            if (string.IsNullOrWhiteSpace(approverUserId))
                return false;

            var purchaseOrder = await _unitOfWork.PurchaseOrders.GetByIdAsync(id);

            if (purchaseOrder == null)
                return false;

            if (purchaseOrder.Status != PurchaseOrderStatus.Submitted)
                return false;

            // Prevent Self Approval
            if (purchaseOrder.CreatedByUserId == approverUserId)
                return false;

            purchaseOrder.Status = PurchaseOrderStatus.Approved;
            purchaseOrder.ApprovedByUserId = approverUserId;
            purchaseOrder.ApprovedAt = DateTime.UtcNow;
            _unitOfWork.PurchaseOrders.Update(purchaseOrder);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Reject Purchase Order
        public async Task<bool> RejectAsync(int id, string approverUserId, string reason)

        {
            if (string.IsNullOrWhiteSpace(approverUserId) || string.IsNullOrWhiteSpace(reason))
                return false;

            var purchaseOrder = await _unitOfWork.PurchaseOrders.GetByIdAsync(id);


            if (purchaseOrder == null)
                return false;

            if (purchaseOrder.Status != PurchaseOrderStatus.Submitted)
                return false;

            // Prevent Self Rejection
            if (purchaseOrder.CreatedByUserId == approverUserId)
                return false;

            purchaseOrder.Status = PurchaseOrderStatus.Rejected;
            purchaseOrder.RejectedByUserId = approverUserId;
            purchaseOrder.RejectedAt = DateTime.UtcNow;
            purchaseOrder.RejectionReason = reason.Trim();
            _unitOfWork.PurchaseOrders.Update(purchaseOrder);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ApproveAsync(int id, string approverUserId, bool isAdmin)
        {
            if (string.IsNullOrWhiteSpace(approverUserId))
                return false;

            var purchaseOrder = await _unitOfWork.PurchaseOrders.GetByIdAsync(id);


            if (purchaseOrder == null)
                return false;

            if (purchaseOrder.Status != PurchaseOrderStatus.Submitted)
                return false;
        

            // Admin is exempt from Maker-Checker
            if (!isAdmin && purchaseOrder.CreatedByUserId == approverUserId)
                return false;

            purchaseOrder.Status = PurchaseOrderStatus.Approved;
            purchaseOrder.ApprovedByUserId = approverUserId;
            purchaseOrder.ApprovedAt = DateTime.UtcNow;
            _unitOfWork.PurchaseOrders.Update(purchaseOrder);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

    }
}
