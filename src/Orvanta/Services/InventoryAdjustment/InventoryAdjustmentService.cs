
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Inventory;

namespace Orvanta.Services.Implementations
{
    public class InventoryAdjustmentService : IInventoryAdjustmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _db;

        public InventoryAdjustmentService(
            IUnitOfWork unitOfWork,
            AppDbContext db)
        {
            _unitOfWork = unitOfWork;
            _db = db;
        }

        public async Task<InventoryAdjustmentIndexViewModel> GetAdjustmentsAsync(
            InventoryAdjustmentFilterViewModel filter)
        {
            filter.Page = Math.Max(1, filter.Page);
            filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

            var result = await _unitOfWork.InventoryAdjustments.GetAllAsync(
                filter.Search,
                filter.WarehouseId,
                filter.Status,
                filter.FromDate,
                filter.ToDate,
                filter.Page,
                filter.PageSize);

            var adjustments = result.Items.Select(a =>
                new InventoryAdjustmentListItemViewModel
                {
                    Id = a.Id,
                    AdjustmentNumber = a.AdjustmentNumber,
                    WarehouseName = a.Warehouse.Name,
                    AdjustmentDate = a.AdjustmentDate,
                    Status = a.Status,
                    Reason = a.Reason,
                    CreatedByName = a.CreatedByUser.FullName,
                    ItemsCount = a.Items.Count,
                    CreatedAt = a.CreatedAt
                }).ToList();

            return new InventoryAdjustmentIndexViewModel
            {
                Adjustments = new PagedResult<InventoryAdjustmentListItemViewModel>
                {
                    Items = adjustments,
                    TotalCount = result.TotalCount,
                    PageNumber = filter.Page,
                    PageSize = filter.PageSize
                },
                Filters = await BuildFilterViewModelAsync(filter)
            };
        }

        // --------------------------------------------------
        // 2. Get Adjustment Details
        // --------------------------------------------------

        public async Task<InventoryAdjustmentDetailsViewModel?> GetDetailsAsync(int id)
        {
            var adjustment =
                await _unitOfWork.InventoryAdjustments.GetByIdAsync(id);

            if (adjustment == null)
                return null;

            var items = adjustment.Items.Select(item => new InventoryAdjustmentDetailsItemViewModel

            {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    SKU = item.Product.SKU,
                    SystemQuantity = item.SystemQuantity,
                    ActualQuantity = item.ActualQuantity,
                    Difference = item.Difference,
                    Notes = item.Notes
                }).ToList();

            return new InventoryAdjustmentDetailsViewModel
            {
                Id = adjustment.Id,
                AdjustmentNumber = adjustment.AdjustmentNumber,
                WarehouseName = adjustment.Warehouse.Name,
                AdjustmentDate = adjustment.AdjustmentDate,
                Status = adjustment.Status,
                Reason = adjustment.Reason,
                CreatedByName = adjustment.CreatedByUser.FullName,
                CreatedAt = adjustment.CreatedAt,
                ApprovedByName = adjustment.ApprovedByUser?.FullName,
                ApprovedAt = adjustment.ApprovedAt,
                TotalSystemQuantity = items.Sum(x => x.SystemQuantity),
                TotalActualQuantity = items.Sum(x => x.ActualQuantity),
                TotalDifference = items.Sum(x => x.Difference),
                Items = items
            };
        }

        // --------------------------------------------------
        // 3. Get Create Form
        // --------------------------------------------------

        public async Task<InventoryAdjustmentCreateViewModel> GetCreateFormAsync()
        {
            return new InventoryAdjustmentCreateViewModel
            {
                AdjustmentDate = DateTime.Today,
                Warehouses = await GetWarehouseSelectListAsync(),
                Products = await GetProductSelectListAsync()
            };
        }

        // --------------------------------------------------
        // 4. Get Update Form
        // --------------------------------------------------

        public async Task<InventoryAdjustmentUpdateViewModel?> GetUpdateFormAsync(int id)
        {
            var adjustment =
                await _unitOfWork.InventoryAdjustments.GetByIdAsync(id);

            if (adjustment == null || adjustment.Status != AdjustmentStatus.Draft)
                return null;

            return new InventoryAdjustmentUpdateViewModel
            {
                Id = adjustment.Id,
                AdjustmentNumber = adjustment.AdjustmentNumber,
                WarehouseId = adjustment.WarehouseId,
                AdjustmentDate = adjustment.AdjustmentDate,
                Reason = adjustment.Reason,

                Items = adjustment.Items.Select(item =>
                    new InventoryAdjustmentItemUpdateViewModel
                    {
                        Id = item.Id,
                        ProductId = item.ProductId,
                        ActualQuantity = item.ActualQuantity,
                        Notes = item.Notes
                    }).ToList(),

                Warehouses = await GetWarehouseSelectListAsync(),
                Products = await GetProductSelectListAsync()
            };
        }

        // --------------------------------------------------
        // 5. Create Adjustment
        // --------------------------------------------------

        public async Task<int> CreateAsync(
            InventoryAdjustmentCreateViewModel model,
            string createdByUserId)
        {
            if (model.Items == null || !model.Items.Any())
                return 0;

            if (!await _db.Users.AnyAsync(u => u.Id == createdByUserId))
                return 0;

            var warehouseExists = await _db.Warehouses
                .AnyAsync(w => w.Id == model.WarehouseId);

            if (!warehouseExists)
                return 0;

            if (!AreItemsValid(model.Items.Select(x =>
                    (x.ProductId, x.ActualQuantity))))
                return 0;

            var productIds = model.Items.Select(x => x.ProductId).ToList();

            var validProducts = await _db.Products
                .Where(p => productIds.Contains(p.Id) && p.IsActive)
                .Select(p => p.Id)
                .ToListAsync();

            if (validProducts.Count != productIds.Distinct().Count())
                return 0;

            var adjustment = new InventoryAdjustment
            {
                AdjustmentNumber = GenerateAdjustmentNumber(),
                WarehouseId = model.WarehouseId,
                AdjustmentDate = model.AdjustmentDate,
                Status = AdjustmentStatus.Draft,
                Reason = model.Reason.Trim(),
                CreatedByUserId = createdByUserId,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var item in model.Items)
            {
                var stock = await _unitOfWork.InventoryStocks
                    .GetByProductAndWarehouseAsync(
                        item.ProductId,
                        model.WarehouseId);

                var systemQuantity = stock?.QuantityOnHand ?? 0;

                adjustment.Items.Add(new InventoryAdjustmentItem
                {
                    ProductId = item.ProductId,
                    SystemQuantity = systemQuantity,
                    ActualQuantity = item.ActualQuantity,
                    Difference = item.ActualQuantity - systemQuantity,
                    Notes = string.IsNullOrWhiteSpace(item.Notes)
                        ? null
                        : item.Notes.Trim()
                });
            }

            await _unitOfWork.InventoryAdjustments.AddAsync(adjustment);

            await _unitOfWork.SaveChangesAsync();

            return adjustment.Id;
        }

        // --------------------------------------------------
        // 6. Update Adjustment
        // --------------------------------------------------

        public async Task<bool> UpdateAsync(
            int id,
            InventoryAdjustmentUpdateViewModel model)
        {
            if (id != model.Id)
                return false;

            if (model.Items == null || !model.Items.Any())
                return false;

            if (!AreItemsValid(model.Items.Select(x =>
                    (x.ProductId, x.ActualQuantity))))
                return false;

            var adjustment =
                await _unitOfWork.InventoryAdjustments.GetByIdAsync(id);

            if (adjustment == null ||
                adjustment.Status != AdjustmentStatus.Draft)
                return false;

            var warehouseExists = await _db.Warehouses
                .AnyAsync(w => w.Id == model.WarehouseId);

            if (!warehouseExists)
                return false;

            var productIds = model.Items.Select(x => x.ProductId).ToList();

            var validProducts = await _db.Products
                .Where(p => productIds.Contains(p.Id) && p.IsActive)
                .Select(p => p.Id)
                .ToListAsync();

            if (validProducts.Count != productIds.Distinct().Count())
                return false;

            adjustment.WarehouseId = model.WarehouseId;
            adjustment.AdjustmentDate = model.AdjustmentDate;
            adjustment.Reason = model.Reason.Trim();

            var submittedItemIds = model.Items
                .Where(x => x.Id > 0)
                .Select(x => x.Id)
                .ToHashSet();

            foreach (var existingItem in adjustment.Items.ToList())
            {
                if (!submittedItemIds.Contains(existingItem.Id))
                {
                    _unitOfWork.InventoryAdjustmentItems.Remove(existingItem);
                }
            }

            foreach (var item in model.Items)
            {
                var existingItem = item.Id > 0
                    ? adjustment.Items.FirstOrDefault(x => x.Id == item.Id)
                    : null;

                // Reject item IDs that do not belong to this adjustment.
                if (item.Id > 0 && existingItem == null)
                    return false;

                var stock = await _unitOfWork.InventoryStocks
                    .GetByProductAndWarehouseAsync(
                        item.ProductId,
                        model.WarehouseId);

                var systemQuantity = stock?.QuantityOnHand ?? 0;

                if (existingItem != null)
                {
                    existingItem.ProductId = item.ProductId;
                    existingItem.SystemQuantity = systemQuantity;
                    existingItem.ActualQuantity = item.ActualQuantity;
                    existingItem.Difference = item.ActualQuantity - systemQuantity;
                    existingItem.Notes = string.IsNullOrWhiteSpace(item.Notes)
                        ? null
                        : item.Notes.Trim();
                }
                else
                {
                    adjustment.Items.Add(new InventoryAdjustmentItem
                    {
                        ProductId = item.ProductId,
                        SystemQuantity = systemQuantity,
                        ActualQuantity = item.ActualQuantity,
                        Difference = item.ActualQuantity - systemQuantity,
                        Notes = string.IsNullOrWhiteSpace(item.Notes)
                            ? null
                            : item.Notes.Trim()
                    });
                }
            }

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        // --------------------------------------------------
        // 7. Submit Adjustment
        // --------------------------------------------------

        public async Task<bool> SubmitAsync(int id)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            try
            {
                var adjustment =
                    await _unitOfWork.InventoryAdjustments.GetByIdAsync(id);

                if (adjustment == null ||
                    adjustment.Status != AdjustmentStatus.Draft ||
                    !adjustment.Items.Any())
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                adjustment.Status = AdjustmentStatus.Pending;

                await _unitOfWork.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // --------------------------------------------------
        // 8. Approve Adjustment
        // --------------------------------------------------


        public async Task<bool> ApproveAsync(int id, string approvedByUserId)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                var adjustment =
                    await _unitOfWork.InventoryAdjustments.GetByIdAsync(id);

                if (adjustment == null ||
                    adjustment.Status != AdjustmentStatus.Pending)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // Check whether the approver is the creator.
                if (adjustment.CreatedByUserId == approvedByUserId)
                {
                    // Self-approval is allowed for Admin only.
                    var isAdmin = await IsUserInRoleAsync(approvedByUserId, "Admin");
                    if (!isAdmin)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }
                }

                var userExists = await _db.Users.AnyAsync(u => u.Id == approvedByUserId);
                if (!userExists)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                var now = DateTime.UtcNow;

                adjustment.Status = AdjustmentStatus.Approved;
                adjustment.ApprovedByUserId = approvedByUserId;
                adjustment.ApprovedAt = now;

                _db.InventoryAdjustmentApprovalHistories.Add(
                    new InventoryAdjustmentApprovalHistory
                    {
                        InventoryAdjustmentId = adjustment.Id,
                        Action = AdjustmentApprovalAction.Approved,
                        PerformedByUserId = approvedByUserId,
                        PerformedAt = now
                    });

                await _unitOfWork.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        // --------------------------------------------------
        // 9. Reject Adjustment
        // --------------------------------------------------

        public async Task<bool> RejectAsync(
            int id,
            string rejectedByUserId,
            string rejectionReason)
        {
            if (string.IsNullOrWhiteSpace(rejectionReason) ||
                rejectionReason.Trim().Length > 500)
                return false;

            await using var transaction =
                await _db.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            try
            {
                var adjustment =
                    await _unitOfWork.InventoryAdjustments.GetByIdAsync(id);

                if (adjustment == null ||
                    adjustment.Status != AdjustmentStatus.Pending)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // The creator cannot review their own adjustment.
                if (adjustment.CreatedByUserId == rejectedByUserId)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                var userExists = await _db.Users
                    .AnyAsync(u => u.Id == rejectedByUserId);

                if (!userExists)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                adjustment.Status = AdjustmentStatus.Rejected;

                _db.InventoryAdjustmentApprovalHistories.Add(
                    new InventoryAdjustmentApprovalHistory
                    {
                        InventoryAdjustmentId = adjustment.Id,
                        Action = AdjustmentApprovalAction.Rejected,
                        PerformedByUserId = rejectedByUserId,
                        PerformedAt = DateTime.UtcNow,
                        Reason = rejectionReason.Trim()
                    });

                await _unitOfWork.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // --------------------------------------------------
        // 10. Post Adjustment
        // --------------------------------------------------

        public async Task<bool> PostAsync(
            int id,
            string postedByUserId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            try
            {
                var adjustment =
                    await _unitOfWork.InventoryAdjustments.GetByIdAsync(id);

                if (adjustment == null ||
                    adjustment.Status != AdjustmentStatus.Approved ||
                    !adjustment.Items.Any())
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                var userExists = await _db.Users
                    .AnyAsync(u => u.Id == postedByUserId);

                if (!userExists)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                foreach (var item in adjustment.Items)
                {
                    var stock = await _unitOfWork.InventoryStocks
                        .GetByProductAndWarehouseAsync(
                            item.ProductId,
                            adjustment.WarehouseId);

                    var currentQuantity = stock?.QuantityOnHand ?? 0;

                    // Prevent posting against an outdated physical count.
                    if (currentQuantity != item.SystemQuantity)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    // Reserved stock must remain available.
                    if (stock != null &&
                        item.ActualQuantity < stock.QuantityReserved)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    var difference = item.ActualQuantity - currentQuantity;

                    // No stock movement is needed when there is no difference.
                    if (difference == 0)
                        continue;

                    if (stock == null)
                    {
                        stock = new InventoryStock
                        {
                            WarehouseId = adjustment.WarehouseId,
                            ProductId = item.ProductId,
                            QuantityOnHand = item.ActualQuantity,
                            QuantityReserved = 0,
                            LastUpdatedAt = DateTime.UtcNow
                        };

                        await _unitOfWork.InventoryStocks.AddAsync(stock);
                    }
                    else
                    {
                        stock.QuantityOnHand = item.ActualQuantity;
                        stock.LastUpdatedAt = DateTime.UtcNow;

                        _unitOfWork.InventoryStocks.Update(stock);
                    }

                    var product = await _db.Products
                        .FirstOrDefaultAsync(p => p.Id == item.ProductId);

                    if (product == null)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    _db.InventoryTransactions.Add(
                        new InventoryTransaction
                        {
                            WarehouseId = adjustment.WarehouseId,
                            ProductId = item.ProductId,
                            TransactionType = difference > 0
                                ? InventoryTransactionType.AdjustmentIn
                                : InventoryTransactionType.AdjustmentOut,
                            Quantity = Math.Abs(difference),
                            UnitCost = product.CostPrice,
                            ReferenceType = "InventoryAdjustment",
                            ReferenceId = adjustment.Id,
                            Notes = $"Adjustment {adjustment.AdjustmentNumber}: {adjustment.Reason}",
                            CreatedByUserId = postedByUserId,
                            CreatedAt = DateTime.UtcNow
                        });
                }

                adjustment.Status = AdjustmentStatus.Posted;

                await _unitOfWork.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                return false;
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();
                return false;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // --------------------------------------------------
        // Helper Methods
        // --------------------------------------------------

        private async Task<InventoryAdjustmentFilterViewModel>
            BuildFilterViewModelAsync(
                InventoryAdjustmentFilterViewModel filter)
        {
            filter.Warehouses = await GetWarehouseSelectListAsync();

            filter.Statuses = Enum.GetValues<AdjustmentStatus>()
                .Select(status => new SelectListItem
                {
                    Value = status.ToString(),
                    Text = status.ToString()
                }).ToList();

            return filter;
        }

        private async Task<IEnumerable<SelectListItem>>
            GetWarehouseSelectListAsync()
        {
            var warehouses =
                await _unitOfWork.Warehouses.GetAllForDropdownAsync();

            return warehouses.Select(w => new SelectListItem
            {
                Value = w.Id.ToString(),
                Text = w.Name
            }).ToList();
        }

        private async Task<IEnumerable<SelectListItem>>
            GetProductSelectListAsync()
        {
            return await _db.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name + " (" + p.SKU + ")"
                })
                .ToListAsync();
        }

        private static bool AreItemsValid(
            IEnumerable<(int ProductId, decimal ActualQuantity)> items)
        {
            var list = items.ToList();

            if (list.Any(x =>
                x.ProductId <= 0 ||
                x.ActualQuantity < 0 ||
                decimal.Round(x.ActualQuantity, 3) != x.ActualQuantity))
            {
                return false;
            }

            return list.Select(x => x.ProductId).Distinct().Count()
                   == list.Count;
        }

        private static string GenerateAdjustmentNumber()
        {
            var uniquePart = Guid.NewGuid()
                .ToString("N")[..16]
                .ToUpperInvariant();

            return $"ADJ-{DateTime.UtcNow:yyyyMMdd}-{uniquePart}";
        }

        private async Task<bool> IsUserInRoleAsync(string userId, string roleName)
        {
            return await (
                from userRole in _db.UserRoles
                join role in _db.Roles
                    on userRole.RoleId equals role.Id
                where userRole.UserId == userId
                      && role.Name == roleName
                select userRole
            ).AnyAsync();
        }
    }
}
