using Pondara.Shared.Models;

namespace Pondara.Shared.Services;

public interface IFoodService
{
    Task<List<Food>> GetFoodsAsync();
    Task<Food?> GetFoodByIdAsync(int id);
    Task SaveFoodAsync(Food food);
    Task DeleteFoodAsync(int id);
    Task<List<Food?>> GetFoodsPaginatedAsync(int pageNumber, int pageSize);
}