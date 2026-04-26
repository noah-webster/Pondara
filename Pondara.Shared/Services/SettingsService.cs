using Microsoft.EntityFrameworkCore;
using Pondara.Shared.Data;
using Pondara.Shared.Models;
using Pondara.Shared.Enums;

namespace Pondara.Shared.Services;

// For now, there will only be one row in the table. So FirstOrDefaultAsync is used.
// Might refactor at some point.

public class SettingsService(IDbContextFactory<AppDbContext> dbFactory) : ISettingsService
{
    public async Task<double> GetCalorieGoalAsync() 
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        return settings.CalorieGoal;
    }
    public async Task<double> GetDoseAsync()
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        return settings.Dose;
    }

    public async Task<double> GetFiberGoalAsync()
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        return settings.FiberGoal;
    }

    public async Task<int> GetMedicationFrequencyAsync()
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        return settings.MedicationFrequency;
    }

    public async Task<MedicationType> GetMedicationTypeAsync()
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        return settings.MedicationType;
    }

    public async Task<double> GetProteinGoalAsync()
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        return settings.ProteinGoal;
    }

    public async Task<double> GetWeightGoalAsync()
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        return settings.WeightGoal;
    }

    public async Task SaveCalorieGoalAsync(double calorieGoal)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        settings.CalorieGoal = calorieGoal;
        db.Settings.Update(settings);
        await db.SaveChangesAsync();
    }

    public async Task SaveDoseAsync(double dose)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        settings.Dose = dose;
        db.Settings.Update(settings);
        await db.SaveChangesAsync();
    }

    public async Task SaveFiberGoalAsync(double fiberGoal)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        settings.FiberGoal = fiberGoal;
        db.Settings.Update(settings);
        await db.SaveChangesAsync();
    }

    public async Task SaveMedicationFrequencyAsync(int medicationFrequency)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        settings.MedicationFrequency = medicationFrequency;
        db.Settings.Update(settings);
        await db.SaveChangesAsync();
    }

    public async Task SaveMedicationTypeAsync(MedicationType medicationType)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        settings.MedicationType = medicationType;
        db.Settings.Update(settings);
        await db.SaveChangesAsync();
    }

    public async Task SaveWeightGoalAsync(double weightGoal)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        settings.WeightGoal = weightGoal;
        db.Settings.Update(settings);
        await db.SaveChangesAsync();
    }

    public async Task SaveProteinGoalAsync(double proteinGoal)
    {
        using var db = await dbFactory.CreateDbContextAsync();
        var settings = await GetFirstOrCreateUserSettings(db);
        settings.ProteinGoal = proteinGoal;
        db.Settings.Update(settings);
        await db.SaveChangesAsync();
    }

    private async Task<UserSettings> GetFirstOrCreateUserSettings(AppDbContext db)
    {
        var settings = await db.Settings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new UserSettings();
            db.Settings.Add(settings);
            await db.SaveChangesAsync();
        }
        return settings;
    }
}