using Microsoft.EntityFrameworkCore;
using Pondara.Shared.Data;
using Pondara.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pondara.Shared.Services;

public class FoodLogService(IDbContextFactory<AppDbContext> dbFactory) : IFoodLogService
{
    public async Task SaveFoodLogAsync(FoodLog foodLog)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        foodLog ??= new();

        if (foodLog.Id == 0)
        {
            db.FoodLogs.Add(foodLog);
        }
        else
        {
            db.FoodLogs.Update(foodLog);
        }

        await db.SaveChangesAsync();
    }

    public async Task<List<Food>> GetFoodsEatenByDateAsync(DateTime dateTime)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var startDate = dateTime.Date;
        var endDate = startDate.AddDays(1);
        return await db.FoodLogs
            .Where(fl => fl.EatenAt >= startDate && fl.EatenAt < endDate)
            .Include(fl => fl.Food)
            .Select(fl => fl.Food)
            .ToListAsync();
    }

    public async Task<double> GetDailyCaloriesAsync(DateTime dateTime)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var startDate = dateTime.Date;
        var endDate = startDate.AddDays(1);
        return await db.FoodLogs
            .Where(fl => fl.EatenAt >= startDate && fl.EatenAt < endDate)
            .SumAsync(f => f.Quantity * (f.Food == null ? 0 : f.Food.Calories));
    }

    public async Task<double> GetDailyFiberAsync(DateTime dateTime)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var startDate = dateTime.Date;
        var endDate = startDate.AddDays(1);
        return await db.FoodLogs
            .Where(fl => fl.EatenAt >= startDate && fl.EatenAt < endDate)
            .SumAsync(fl => fl.Quantity * (fl.Food == null ? 0 : fl.Food.Fiber));
    }

    public async Task<double> GetDailyProteinAsync(DateTime dateTime)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var startDate = dateTime.Date;
        var endDate = startDate.AddDays(1);
        return await db.FoodLogs
            .Where(fl => fl.EatenAt >= startDate && fl.EatenAt < endDate)
            .SumAsync(fl => fl.Quantity * (fl.Food == null ? 0 : fl.Food.Protein));
    }

    public async Task<List<FoodLog>> GetFoodLogsByDateAsync(DateTime dateTime)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var startDate = dateTime.Date;
        var endDate = startDate.AddDays(1);
        return await db.FoodLogs
            .Where(fl => fl.EatenAt >= startDate && fl.EatenAt < endDate)
            .Include(fl => fl.Food)
            .ToListAsync();
    }

    public async Task DeleteFoodLogAsync(int id)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        await db.FoodLogs
            .Where(fl => fl.Id == id)
            .ExecuteDeleteAsync();
    }
}

