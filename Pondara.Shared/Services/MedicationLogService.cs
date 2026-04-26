using Microsoft.EntityFrameworkCore;
using Pondara.Shared.Data;
using Pondara.Shared.Models;

namespace Pondara.Shared.Services;

public class MedicationLogService(AppDbContext db) : IMedicationLogService
{
    public async Task DeleteMedicationLogAsync(int id)
    {
        await db.MedicationLogs
            .Where(m => m.id == id)
            .ExecuteDeleteAsync();
    }

    public async Task<List<MedicationLog>> GetAllMedicationLogsAsync()
    {
        return await db.MedicationLogs.ToListAsync();
    }

    public async Task SaveMedicationLogAsync(MedicationLog medicationLog)
    {
        if (medicationLog.id == 0) db.MedicationLogs.Add(medicationLog);
        else db.MedicationLogs.Update(medicationLog);
        await db.SaveChangesAsync();
    }
}