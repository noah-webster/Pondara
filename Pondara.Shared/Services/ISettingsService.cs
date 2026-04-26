using Pondara.Shared.Enums;

namespace Pondara.Shared.Services;

public interface ISettingsService
{
    Task SaveWeightGoalAsync(double weightGoal);
    Task<double> GetWeightGoalAsync();

    Task SaveCalorieGoalAsync(double calorieGoal);
    Task<double> GetCalorieGoalAsync();

    Task SaveFiberGoalAsync(double fiberGoal);
    Task<double> GetFiberGoalAsync();

    Task SaveProteinGoalAsync(double proteinGoal);
    Task<double> GetProteinGoalAsync();

    Task SaveDoseAsync(double dose);
    Task<double> GetDoseAsync();

    Task SaveMedicationTypeAsync(MedicationType medicationType);
    Task<MedicationType> GetMedicationTypeAsync();

    Task SaveMedicationFrequencyAsync(int medicationFrequency);
    Task<int> GetMedicationFrequencyAsync();
}
