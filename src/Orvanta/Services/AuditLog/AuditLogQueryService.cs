
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.AuditLogs;

namespace Orvanta.Services.Implementations
{
    public class AuditLogQueryService : IAuditLogQueryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuditLogQueryService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<AuditLogIndexViewModel> GetAllAsync(AuditLogIndexViewModel model)
        {
            const int maxPageSize = 100;

            model.PageSize = Math.Clamp(model.PageSize, 1, maxPageSize);
            model.CurrentPage = Math.Max(1, model.CurrentPage);

            var query = _unitOfWork.AuditLogs.GetAll();

            // Search
            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                query = query.Where(a =>
                    a.Action.Contains(search) ||
                    a.EntityType.Contains(search) ||
                    a.User.FullName.Contains(search) ||
                    (a.User.UserName != null &&
                     a.User.UserName.Contains(search)) ||
                    (a.IpAddress != null &&
                     a.IpAddress.Contains(search)));
            }

            // Action Filter
            if (!string.IsNullOrWhiteSpace(model.Action))
            {
                query = query.Where(a => a.Action == model.Action);
            }

            // Entity Type Filter
            if (!string.IsNullOrWhiteSpace(model.EntityType))
            {
                query = query.Where(a =>
                    a.EntityType == model.EntityType);
            }

            // User Filter
            if (!string.IsNullOrWhiteSpace(model.UserId))
            {
                query = query.Where(a => a.UserId == model.UserId);
            }

            // Date Filters
            if (model.FromDate.HasValue)
            {
                var fromDate = model.FromDate.Value.Date;

                query = query.Where(a =>
                    a.CreatedAt >= fromDate);
            }

            if (model.ToDate.HasValue)
            {
                var toDateExclusive = model.ToDate.Value.Date.AddDays(1);

                query = query.Where(a =>
                    a.CreatedAt < toDateExclusive);
            }

            // Total Records
            model.TotalRecords = await query.CountAsync();

            // Pagination
            if (model.TotalRecords == 0)
            {
                model.CurrentPage = 1;
            }
            else
            {
                model.CurrentPage = Math.Min(
                    model.CurrentPage,
                    model.TotalPages);
            }

            model.AuditLogs = await query.OrderByDescending(a => a.CreatedAt)
                .ThenByDescending(a => a.Id).Skip((model.CurrentPage - 1) * model.PageSize)
                .Take(model.PageSize)
                .Select(a => new AuditLogItemViewModel
                {
                    Id = a.Id,
                    UserName = a.User.FullName,
                    Action = a.Action,
                    EntityType = a.EntityType,
                    EntityId = a.EntityId,
                    IpAddress = a.IpAddress,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            // Dropdowns
            model.Users = await _userManager.Users.AsNoTracking().OrderBy(u => u.FullName).Select(u => new SelectListItem
            {
                    Value = u.Id,
                    Text = u.FullName
            }).ToListAsync();
            model.Actions = await query
                .Select(a => a.Action)
                .Distinct()
                .OrderBy(a => a)
                .Select(a => new SelectListItem
                {
                    Value = a,
                    Text = a
                })
                .ToListAsync();

            model.EntityTypes = await query
                .Select(a => a.EntityType)
                .Distinct()
                .OrderBy(e => e)
                .Select(e => new SelectListItem
                {
                    Value = e,
                    Text = e
                })
                .ToListAsync();

            return model;
        }

        public async Task<AuditLogDetailsViewModel?> GetDetailsAsync(
            int id)
        {
            var auditLog = await _unitOfWork.AuditLogs.GetByIdAsync(id);

            if (auditLog == null)
                return null;

            return new AuditLogDetailsViewModel
            {
                Id = auditLog.Id,
                UserName = auditLog.User.FullName,
                UserId = auditLog.UserId,
                Action = auditLog.Action,
                EntityType = auditLog.EntityType,
                EntityId = auditLog.EntityId,
                OldValues = auditLog.OldValues,
                NewValues = auditLog.NewValues,
                IpAddress = auditLog.IpAddress,
                CreatedAt = auditLog.CreatedAt
            };
        }
    }
}
    