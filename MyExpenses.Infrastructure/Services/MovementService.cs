using Microsoft.EntityFrameworkCore;
using MyExpenses.Application.Categories;
using MyExpenses.Application.Common;
using MyExpenses.Application.Movements;
using MyExpenses.Domain.Entities;
using MyExpenses.Infrastructure.Persistence;

namespace MyExpenses.Infrastructure.Services;

public class MovementService(MyExpensesDbContext db) : IMovementService
{    
    public async Task<IReadOnlyList<MovementResponse>> GetAllAsync(MovementFilter filter, CancellationToken cancellationToken)
    {
        const int currentUserId = 1;

        var query = db.Movements.Where(m => m.UserId == currentUserId);

        if (filter.From is not null)
            query = query.Where(m => m.Date >= filter.From);

        if (filter.To is not null)
            query = query.Where(m => m.Date <= filter.To);

        if (filter.CategoryId is not null)
            query = query.Where(m => m.CategoryId == filter.CategoryId);

        if (filter.MovementType is not null)
            query = query.Where(m => m.MovementType == filter.MovementType);

        if (filter.PaymentMethod is not null)
            query = query.Where(m => m.PaymentMethod == filter.PaymentMethod);

        return await query
            .OrderByDescending(m => m.Date)
            .Join(db.Categories, m => m.CategoryId, c => c.Id,
                (m, c) => new MovementResponse(m.Id, m.Amount, m.Date, m.Description, m.Notes,
                    m.MovementType, m.PaymentMethod, m.CategoryId, c.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task<MovementResponse> CreateAsync(CreateMovementRequest request, CancellationToken cancellationToken)
    {
        const int currentUserId = 1;

        var categoryName = await db.Categories
            .Where(c => c.Id == request.CategoryId && (c.UserId == null || c.UserId == currentUserId))
            .Select(c => c.Name)
            .FirstOrDefaultAsync(cancellationToken);

        if (categoryName is null)
            throw new ArgumentException("La categoría no existe.", nameof(request.CategoryId));

        var movement = new Movement(request.Amount, request.Date, request.Description, request.Notes, 
            request.MovementType, request.PaymentMethod, request.CategoryId, currentUserId);

        db.Movements.Add(movement);
        await db.SaveChangesAsync(cancellationToken);

        return new MovementResponse(movement.Id, movement.Amount, movement.Date, movement.Description, 
            movement.Notes, movement.MovementType, movement.PaymentMethod, movement.CategoryId, categoryName);
    }
}
