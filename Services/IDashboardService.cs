using PatchPortal.Models.ViewModels;

namespace PatchPortal.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardDataAsync();
    }
}
