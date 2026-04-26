using Microsoft.EntityFrameworkCore;
using Pondara.Shared.Models;

namespace Pondara.Shared.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Food> Foods => Set<Food>();
    public DbSet<FoodLog> FoodLogs => Set<FoodLog>();
    public DbSet<WeightLog> WeightLogs => Set<WeightLog>();
    public DbSet<MedicationLog> MedicationLogs => Set<MedicationLog>();
    public DbSet<UserSettings> Settings => Set<UserSettings>();
}