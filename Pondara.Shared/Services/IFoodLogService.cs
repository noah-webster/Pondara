using Pondara.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pondara.Shared.Services;

public interface IFoodLogService
{
    Task SaveFoodLogAsync(FoodLog foodLog);
    Task<List<Food>> GetFoodsEatenByDateAsync(DateTime dateTime);
    Task<double> GetDailyCaloriesAsync(DateTime dateTime);
    Task<double> GetDailyFiberAsync(DateTime dateTime);
    Task<double> GetDailyProteinAsync(DateTime dateTime);
    Task<List<FoodLog>> GetFoodLogsByDateAsync(DateTime dateTime);
    Task DeleteFoodLogAsync(int id);
}
