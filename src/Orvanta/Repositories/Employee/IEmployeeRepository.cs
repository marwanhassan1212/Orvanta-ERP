
using Orvanta.ViewModels;

namespace Orvanta.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<EmployeeListViewModel> GetPagedAsync(string? searchTerm, bool? isActive, int page, int pageSize);
    }
}
