
using System.Data;
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Services.Interfaces;

namespace Orvanta.Services.Implementations
{
    public class InventoryAdjustmentApprovalService
        : IInventoryAdjustmentApprovalService
    {
        private readonly AppDbContext _context;

        public InventoryAdjustmentApprovalService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<(bool Success, string Message)> ApproveAsync(
            int adjustmentId,
            string performedByUserId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var adjustment = await _context.InventoryAdjustments
                    .Include(x => x.Items)
                    .FirstOrDefaultAsync(x => x.Id == adjustmentId);

                if (adjustment == null)
                    return (false, "Adjustment not found.");

                if (adjustment.Status != AdjustmentStatus.Pending)
                    return (false, "Only pending adjustments can be approved.");

                if (!adjustment.Items.Any())
                    return (false, "Cannot approve an adjustment without items.");

                var userExists = await _context.Users
                    .AnyAsync(x => x.Id == performedByUserId);

                if (!userExists)
                    return (false, "Invalid approving user.");

                // Check whether the approving user is an Admin.
                var isAdmin = await (
                    from userRole in _context.UserRoles
                    join role in _context.Roles
                        on userRole.RoleId equals role.Id
                    where userRole.UserId == performedByUserId
                          && role.Name == "Admin"
                    select userRole
                ).AnyAsync();

                // Only Admin can approve their own adjustment.
                if (adjustment.CreatedByUserId == performedByUserId && !isAdmin)
                    return (false, "You cannot approve your own adjustment.");

                adjustment.Status = AdjustmentStatus.Approved;
                adjustment.ApprovedByUserId = performedByUserId;
                adjustment.ApprovedAt = DateTime.UtcNow;

                var history = new InventoryAdjustmentApprovalHistory
                {
                    InventoryAdjustmentId = adjustment.Id,
                    Action = AdjustmentApprovalAction.Approved,
                    PerformedByUserId = performedByUserId,
                    PerformedAt = DateTime.UtcNow,
                    Reason = null
                };

                _context.InventoryAdjustmentApprovalHistories.Add(history);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, "Adjustment approved successfully.");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task<(bool Success, string Message)> RejectAsync(int adjustmentId, string performedByUserId, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                return (false, "Rejection reason is required.");

            reason = reason.Trim();

            if (reason.Length > 500)
                return (false, "Rejection reason cannot exceed 500 characters.");

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);


            try
            {
                var adjustment = await _context.InventoryAdjustments.FirstOrDefaultAsync(x => x.Id == adjustmentId);
                if (adjustment == null)
                    return (false, "Adjustment not found.");

                if (adjustment.Status != AdjustmentStatus.Pending)
                    return (false, "Only pending adjustments can be rejected.");

                if (adjustment.CreatedByUserId == performedByUserId)
                    return (false, "You cannot reject your own adjustment.");

                var userExists = await _context.Users.AnyAsync(x => x.Id == performedByUserId);
                if (!userExists)
                    return (false, "Invalid rejecting user.");
                adjustment.Status = AdjustmentStatus.Rejected;
                var history = new InventoryAdjustmentApprovalHistory
                {
                    InventoryAdjustmentId = adjustment.Id,
                    Action = AdjustmentApprovalAction.Rejected,
                    PerformedByUserId = performedByUserId,
                    PerformedAt = DateTime.UtcNow,
                    Reason = reason
                };

                _context.InventoryAdjustmentApprovalHistories.Add(history);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return (true, "Adjustment rejected successfully.");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
