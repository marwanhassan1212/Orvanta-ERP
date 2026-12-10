
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Suppliers;

namespace Orvanta.Services.Implementations
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SupplierService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SupplierIndexViewModel> GetAllAsync(SupplierFilterViewModel filter)

        {
            var result = await _unitOfWork.Suppliers.GetFilteredAsync(filter);
            var suppliers = new PagedResult<SupplierListItemViewModel>
            {
                Items = result.Items.Select(s => new SupplierListItemViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Phone = s.Phone,
                    TaxNumber = s.TaxNumber,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt
                }).ToList(),

                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };

            return new SupplierIndexViewModel
            {
                Filter = filter,
                Suppliers = suppliers
            };
        }

        public async Task<SupplierUpdateViewModel?> GetByIdAsync(int id)
        {
            var supplier = await _unitOfWork.Suppliers.GetByIdAsync(id);

            if (supplier == null)
                return null;

            return new SupplierUpdateViewModel
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Email = supplier.Email,
                Phone = supplier.Phone,
                Address = supplier.Address,
                TaxNumber = supplier.TaxNumber,
                IsActive = supplier.IsActive
            };
        }

        public async Task<SupplierDetailsViewModel?> GetDetailsAsync(int id)
        {
            return await _unitOfWork.Suppliers.GetDetailsAsync(id);
        }

        public async Task<string?> CreateAsync(SupplierCreateViewModel model)
        {
            var taxNumber = NormalizeOptional(model.TaxNumber);

            if (taxNumber != null &&
                await _unitOfWork.Suppliers.ExistsByTaxNumberAsync(taxNumber))
            {
                return "A supplier with this tax number already exists.";
            }

            var supplier = new Supplier
            {
                Name = model.Name.Trim(),
                Email = NormalizeOptional(model.Email),
                Phone = NormalizeOptional(model.Phone),
                Address = NormalizeOptional(model.Address),
                TaxNumber = taxNumber,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Suppliers.AddAsync(supplier);

            try
            {
                await _unitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (IsTaxNumberDuplicate(ex))
            {
                return "A supplier with this tax number already exists.";
            }

            return null;
        }

        public async Task<string?> UpdateAsync(SupplierUpdateViewModel model)
        {
            var supplier = await _unitOfWork.Suppliers.GetByIdAsync(model.Id);

            if (supplier == null)
                return "Supplier not found.";

            var taxNumber = NormalizeOptional(model.TaxNumber);

            if (taxNumber != null && await _unitOfWork.Suppliers.ExistsByTaxNumberAsync(taxNumber, model.Id))
            {
                return "A supplier with this tax number already exists.";
            }

            supplier.Name = model.Name.Trim();
            supplier.Email = NormalizeOptional(model.Email);
            supplier.Phone = NormalizeOptional(model.Phone);
            supplier.Address = NormalizeOptional(model.Address);
            supplier.TaxNumber = taxNumber;
            supplier.IsActive = model.IsActive;
            _unitOfWork.Suppliers.Update(supplier);

            try
            {
                await _unitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (IsTaxNumberDuplicate(ex))
            {
                return "A supplier with this tax number already exists.";
            }

            return null;
        }

        public async Task<bool> ChangeStatusAsync(int id, bool isActive)
        {
            var supplier = await _unitOfWork.Suppliers.GetByIdAsync(id);

            if (supplier == null)
                return false;

            supplier.IsActive = isActive;
            _unitOfWork.Suppliers.Update(supplier);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static bool IsTaxNumberDuplicate(DbUpdateException exception)
        {
            var current = exception.InnerException;

            while (current != null)
            {
                if (current is SqlException sqlException && (sqlException.Number == 2601 ||
                     sqlException.Number == 2627) && sqlException.Message.Contains(
                        "IX_Suppliers_TaxNumber",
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
