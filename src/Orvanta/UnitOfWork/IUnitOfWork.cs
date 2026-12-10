
namespace Orvanta.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Categories { get; }
        IProductRepository Products { get; }
        ICustomerRepository Customers { get; }
        ISupplierRepository Suppliers { get; }
        IWarehouseRepository Warehouses { get; }
        IEmployeeRepository Employees { get; }
       
        Task<int> SaveChangesAsync();

        int SaveChanges();
    }
}
