using Pondara.Shared.Models;

namespace Pondara.Shared.Services;

public interface IWeightLogService
{
    public Task DeleteWeightLogAsync(int id);
    public Task<List<WeightLog>> GetAllWeightLogsAsync();
    public Task<WeightLog?> GetWeightLogByIdAsync(int id);
    public Task SaveWeightLogAsync(WeightLog weightLog);
    public Task<WeightLog?> GetMostRecentLog();
}
