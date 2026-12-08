
using Orvanta.Data;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;

        public IProductRepository Products { get; }
        public ICategoryRepository Categories { get; }

        public UnitOfWork(AppDbContext db,
            ICategoryRepository categoryRepository,
            IProductRepository productRepository)
        {
            _db = db;
            Categories = categoryRepository;
            Products = productRepository;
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
