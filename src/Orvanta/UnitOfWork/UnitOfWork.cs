
using Orvanta.Data;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;

        public IProductRepository Products { get; }
        public ICategoryRepository Categories { get; }
        public ICustomerRepository Customers { get; }
        public ISupplierRepository Suppliers { get; }
        public IWarehouseRepository Warehouses { get; }
        public IEmployeeRepository Employees { get; }

        public UnitOfWork(AppDbContext db,
            ICategoryRepository categoryRepository,
            IProductRepository productRepository,
            ICustomerRepository customerRepository,
            ISupplierRepository supplierRepository,
            IWarehouseRepository warehouseRepository,
            IEmployeeRepository employeeRepository)
        {
            _db = db;
            Categories = categoryRepository;
            Products = productRepository;
            Customers = customerRepository;
            Suppliers = supplierRepository;
            Warehouses = warehouseRepository;
            Employees = employeeRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }

        public int SaveChanges()
        {
            return _db.SaveChanges();
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
