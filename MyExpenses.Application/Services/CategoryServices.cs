using Microsoft.EntityFrameworkCore;
using MyExpenses.Application.Categories;
using MyExpenses.Application.Common;
using MyExpenses.Domain.Entities;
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

    public async Task<CategoryResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await db.Categories
            .Where(c => c.Id == id)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Description, c.UserId == null))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        const int currentUserId = 1;

        var exists = await db.Categories
            .AnyAsync(c => c.UserId == currentUserId && c.Name == request.Name, cancellationToken);

        if (exists)
            throw new ConflictException($"Ya existe una categoria llamada '{request.Name}'.");

        var category = new Category(request.Name, request.Description, currentUserId);

        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellationToken);

        return new CategoryResponse(category.Id, category.Name, category.Description, false);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        const int currentUserId = 1;

        var category = await db.Categories
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == currentUserId, cancellationToken);

        if (category is null)
            return false;

        var exists = await db.Categories
            .AnyAsync(c => c.UserId == currentUserId && c.Name == request.Name && c.Id != id, cancellationToken);

        if(exists)
            throw new ConflictException($"Ya existe una categoría llamada '{request.Name}'.");

        category.Update(request.Name, request.Description);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        const int currentUserId = 1; // Temporal: en la semana 5 vendrá del token JWT

        var category = await db.Categories
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == currentUserId, cancellationToken);

        if (category is null)
            return false;

        var hasMovements = await db.Movements.AnyAsync(m => m.CategoryId == id, cancellationToken);

        if (hasMovements)
            throw new ConflictException("No se puede eliminar una categoría que tiene movimientos.");

        db.Categories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
