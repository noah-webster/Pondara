using Pondara.Shared.Models;

namespace Pondara.Shared.Services;

public interface IMedicationLogService 
{
    public Task<List<MedicationLog>> GetAllMedicationLogsAsync();
    public Task SaveMedicationLogAsync(MedicationLog medicationLog);
    public Task DeleteMedicationLogAsync(int id);
}