using Microsoft.EntityFrameworkCore;
using MyExpenses.Application.Categories;
using MyExpenses.Infrastructure.Persistence;

namespace MyExpenses.Application.Services;

public class CategoryServices(MyExpensesDbContext db) : ICategoryService
{    
    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Description, c.UserId == null))
            .ToListAsync(cancellationToken);
    }
}
