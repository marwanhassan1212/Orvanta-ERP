
using Microsoft.AspNetCore.Identity;
using Orvanta.ViewModels;

namespace Orvanta.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeListViewModel> GetAllAsync(string? searchTerm, bool? isActive, int page);
        Task<EditEmployeeViewModel?> GetForEditAsync(string id);
        Task<IdentityResult> CreateAsync(CreateEmployeeViewModel model);
        Task<IdentityResult?> UpdateAsync(EditEmployeeViewModel model, string currentUserId);
        Task<IdentityResult?> SetActiveAsync(string id, bool isActive, string currentUserId);
    }
}
