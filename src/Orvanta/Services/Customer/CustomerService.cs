using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Customers;

namespace Orvanta.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get All Customers
        public async Task<CustomerIndexViewModel> GetAllAsync(
            CustomerFilterViewModel filter)
        {
            var result = await _unitOfWork.Customers.GetFilteredAsync(filter);

            return new CustomerIndexViewModel
            {
                Filter = filter,

                Customers = new PagedResult<CustomerListItemViewModel>
                {
                    Items = result.Items.Select(c => new CustomerListItemViewModel
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Email = c.Email,
                        Phone = c.Phone,
                        TaxNumber = c.TaxNumber,
                        IsActive = c.IsActive,
                        CreatedAt = c.CreatedAt
                    }).ToList(),

                    PageNumber = result.PageNumber,
                    PageSize = result.PageSize,
                    TotalCount = result.TotalCount
                }
            };
        }

        // Get Customer By Id
        public async Task<CustomerUpdateViewModel?> GetByIdAsync(int id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer == null)
                return null;

            return new CustomerUpdateViewModel
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address,
                TaxNumber = customer.TaxNumber,
                IsActive = customer.IsActive
            };
        }

        // Get Customer Details
        public async Task<CustomerDetailsViewModel?> GetDetailsAsync(int id)
        {
            return await _unitOfWork.Customers.GetDetailsAsync(id);
        }

        // Create Customer
        public async Task<string?> CreateAsync(CustomerCreateViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.TaxNumber))
            {
                if (await _unitOfWork.Customers.ExistsByTaxNumberAsync(model.TaxNumber))
                    return "Tax number already exists.";
            }

            var customer = new Customer
            {
                Name = model.Name.Trim(),

                Email = string.IsNullOrWhiteSpace(model.Email)
                    ? null : model.Email.Trim(),

                Phone = string.IsNullOrWhiteSpace(model.Phone)
                    ? null : model.Phone.Trim(),

                Address = string.IsNullOrWhiteSpace(model.Address)
                    ? null : model.Address.Trim(),

                TaxNumber = string.IsNullOrWhiteSpace(model.TaxNumber)
                    ? null : model.TaxNumber.Trim(),

                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Customers.AddAsync(customer);

            await _unitOfWork.SaveChangesAsync();

            return null;
        }

        // Update Customer
        public async Task<string?> UpdateAsync(CustomerUpdateViewModel model)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(model.Id);

            if (customer == null)
                return "Customer not found.";

            if (!string.IsNullOrWhiteSpace(model.TaxNumber))
            {
                if (await _unitOfWork.Customers.ExistsByTaxNumberAsync(
                    model.TaxNumber, model.Id))
                {
                    return "Tax number already exists.";
                }
            }

            customer.Name = model.Name.Trim();

            customer.Email = string.IsNullOrWhiteSpace(model.Email)
                ? null : model.Email.Trim();

            customer.Phone = string.IsNullOrWhiteSpace(model.Phone)
                ? null : model.Phone.Trim();

            customer.Address = string.IsNullOrWhiteSpace(model.Address)
                ? null : model.Address.Trim();

            customer.TaxNumber = string.IsNullOrWhiteSpace(model.TaxNumber)
                ? null : model.TaxNumber.Trim();

            customer.IsActive = model.IsActive;

            _unitOfWork.Customers.Update(customer);

            await _unitOfWork.SaveChangesAsync();

            return null;
        }

        // Change Customer Status
        public async Task<bool> ChangeStatusAsync(int id, bool isActive)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer == null)
                return false;

            customer.IsActive = isActive;

            _unitOfWork.Customers.Update(customer);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
