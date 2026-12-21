using GymSystemDemo.ViewModels.AnalyticalModels;

namespace GymSystemDemo.Services.Interfaces
{
    public interface IAnalyticalService
    {
        Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default);
    }
}
