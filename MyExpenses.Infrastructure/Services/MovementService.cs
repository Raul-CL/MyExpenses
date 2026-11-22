using Microsoft.EntityFrameworkCore;
using MyExpenses.Application.Movements;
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
}
