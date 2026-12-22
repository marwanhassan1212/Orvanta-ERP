
using Orvanta.ViewModels.Deliveries;

namespace Orvanta.Services.Interfaces
{
    public interface IDeliveryService
    {
        Task<DeliveryIndexViewModel> GetAllAsync(DeliveryIndexViewModel model);
        Task<DeliveryDetailsViewModel?> GetByIdAsync(int id, string userId);
        Task<int> CreateAsync(DeliveryCreateViewModel model, string userId);
        Task<bool> UpdateAsync(DeliveryEditViewModel model, string userId);
        Task<bool> AssignAsync(int id, int driverId, string userId);
        Task<bool> PickupAsync(int id, string userId);
        Task<bool> StartTransitAsync(int id, string userId);
        Task<bool> MarkDeliveredAsync(int id, string userId);
        Task<bool> MarkFailedAsync(int id, string userId, string reason);
        Task<bool> CancelAsync(int id, string userId, string reason);
    }
}
