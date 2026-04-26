using Microsoft.EntityFrameworkCore;
using Pondara.Shared.Data;
using Pondara.Shared.Models;

namespace Pondara.Shared.Services;

public class FoodService(AppDbContext db): IFoodService
{
    public async Task<List<Food>> GetFoodsAsync()
    {
        return await db.Foods.ToListAsync();
    }

    public async Task<Food?> GetFoodByIdAsync(int id)
    {
        return await db.Foods.FindAsync(id);
    }

    public async Task SaveFoodAsync(Food food)
    {
        if (food.Id == 0) db.Foods.Add(food);
        else db.Foods.Update(food);
        
        await db.SaveChangesAsync();
    }

    public async Task DeleteFoodAsync(int id)
    {
        await db.Foods
            .Where(f => f.Id == id)
            .ExecuteDeleteAsync();
    }

    public async Task<List<Food?>> GetFoodsPaginatedAsync(int pageNumber, int pageSize)
    {
        return await db.Foods
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}