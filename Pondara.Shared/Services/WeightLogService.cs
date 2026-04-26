using Microsoft.EntityFrameworkCore;
using Pondara.Shared.Data;
using Pondara.Shared.Models;

namespace Pondara.Shared.Services;

public class WeightLogService(AppDbContext db) : IWeightLogService
{
    public async Task DeleteWeightLogAsync(int id)
    {
        await db.WeightLogs
            .Where(w => w.Id == id)
            .ExecuteDeleteAsync();  
    }

    public async Task<List<WeightLog>> GetAllWeightLogsAsync()
    {
        return await db.WeightLogs
            .OrderByDescending(w => w.WeighedAt)
            .ToListAsync();
    }

    public async Task<WeightLog?> GetMostRecentLog()
    {
        return await db.WeightLogs
            .OrderByDescending(w => w.WeighedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<WeightLog?> GetWeightLogByIdAsync(int id)
    {
        return await db.WeightLogs
            .FindAsync(id);
    }

    public async Task SaveWeightLogAsync(WeightLog weightLog)
    {
        if (weightLog.Id == 0) db.WeightLogs.Add(weightLog);
        else db.WeightLogs.Update(weightLog);

        await db.SaveChangesAsync();
    }
}