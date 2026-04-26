using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Pondara.Shared.Services;
using Pondara.Services;
using Pondara.Shared.Data;
using Pondara.Shared.Models;

namespace Pondara;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => { fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular"); });

        // Add device-specific services used by the Pondara.Shared project
        builder.Services.AddSingleton<IFormFactor, FormFactor>();
        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddBlazorBootstrap();
        builder.Services.AddScoped<IFoodService, FoodService>();
        builder.Services.AddScoped<IFoodLogService, FoodLogService>();
        builder.Services.AddScoped<ISettingsService, SettingsService>();
        builder.Services.AddScoped<IWeightLogService, WeightLogService>();
        builder.Services.AddScoped<IMedicationLogService, MedicationLogService>();

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pondara.db");
        builder.Services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif
        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
            using var db = dbFactory.CreateDbContext();
            
            db.Database.Migrate();

            if (!db.Settings.Any())
            {
                db.Settings.Add(new UserSettings());
                db.SaveChanges();
            }
        }

        return app;
    }
}