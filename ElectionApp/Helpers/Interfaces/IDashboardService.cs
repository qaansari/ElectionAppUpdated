using ElectionApp.Models;
using ElectionApp.ViewModels;

namespace ElectionApp.Helpers
{
    public interface IDashboardService
    {
        Task<DashbaordVM> GetSummaryAsync();
        Task<List<DashboardConstituencyVM>> GetConstituenciesDataAsync(DashboardFilterRequest? filter = null);
        Task<List<AssemblyTypeVM>> GetAssemblyTypesAsync();
        Task<List<PartyVM>> GetPartiesAsync();
        Task<List<ElectionVM>> GetElectionsAsync();
    }
}