
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Warehouses;

namespace Orvanta.Services.Implementations
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IUnitOfWork _unitOfWork;

        public WarehouseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get warehouses with filtering and pagination
        public async Task<WarehouseIndexViewModel> GetAllAsync(WarehouseFilterViewModel filter)
        {
            var result = await _unitOfWork.Warehouses.GetFilteredAsync(filter);
            var warehouses = new PagedResult<WarehouseListItemViewModel>
            {
                Items = result.Items.Select(w => new WarehouseListItemViewModel
                {
                    Id = w.Id,
                    Name = w.Name,
                    Code = w.Code,
                    Location = w.Location,
                    IsActive = w.IsActive,
                    CreatedAt = w.CreatedAt
                }).ToList(),
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };

            return new WarehouseIndexViewModel
            {
                Filter = filter,
                Warehouses = warehouses
            };
        }

        // Get warehouse for editing
        public async Task<WarehouseUpdateViewModel?> GetByIdAsync(int id)
        {
            var warehouse = await _unitOfWork.Warehouses.GetByIdAsync(id);

            if (warehouse == null)
                return null;

            return new WarehouseUpdateViewModel
            {
                Id = warehouse.Id,
                Name = warehouse.Name,
                Code = warehouse.Code,
                Location = warehouse.Location,
                IsActive = warehouse.IsActive
            };
        }

        // Get warehouse details
        public async Task<WarehouseDetailsViewModel?> GetDetailsAsync(int id)
        {
            return await _unitOfWork.Warehouses.GetDetailsAsync(id);
        }

        // Create warehouse
        public async Task<string?> CreateAsync(WarehouseCreateViewModel model)
        {
            var code = model.Code.Trim();

            if (await _unitOfWork.Warehouses.ExistsByCodeAsync(code))
                return "A warehouse with this code already exists.";

            var warehouse = new Warehouse
            {
                Name = model.Name.Trim(),
                Code = code,
                Location = NormalizeOptional(model.Location),
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Warehouses.AddAsync(warehouse);
            try
            {
                await _unitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (IsCodeDuplicate(ex))
            {
                return "A warehouse with this code already exists.";
            }

            return null;
        }

        // Update warehouse
        public async Task<string?> UpdateAsync(WarehouseUpdateViewModel model)
        {
            var warehouse = await _unitOfWork.Warehouses.GetByIdAsync(model.Id);

            if (warehouse == null)
                return "Warehouse not found.";

            var code = model.Code.Trim();

            if (await _unitOfWork.Warehouses.ExistsByCodeAsync(code, model.Id))
                return "A warehouse with this code already exists.";

            warehouse.Name = model.Name.Trim();
            warehouse.Code = code;
            warehouse.Location = NormalizeOptional(model.Location);
            warehouse.IsActive = model.IsActive;

            _unitOfWork.Warehouses.Update(warehouse);

            try
            {
                await _unitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (IsCodeDuplicate(ex))
            {
                return "A warehouse with this code already exists.";
            }

            return null;
        }

        // Activate / Deactivate warehouse
        public async Task<bool> ChangeStatusAsync(int id, bool isActive)
        {
            var warehouse = await _unitOfWork.Warehouses.GetByIdAsync(id);

            if (warehouse == null)
                return false;

            warehouse.IsActive = isActive;
            _unitOfWork.Warehouses.Update(warehouse);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Normalize optional strings
        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        // Detect duplicate Code constraint violations
        private static bool IsCodeDuplicate(DbUpdateException exception)
        {
            var current = exception.InnerException;

            while (current != null)
            {
                if (current is SqlException sqlException && (sqlException.Number == 2601 ||
                     sqlException.Number == 2627) && sqlException.Message.Contains("IX_Warehouses_Code",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                current = current.InnerException;
            }

            return false;
        }
    }
}
