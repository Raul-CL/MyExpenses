using MyExpenses.Application.Common;

namespace MyExpenses.Application.Movements;

public interface IMovementService
{
    Task<PagedResult<MovementResponse>> GetAllAsync(MovementFilter filter, CancellationToken cancellationToken);
    Task<MovementResponse> CreateAsync(CreateMovementRequest request, CancellationToken cancellationToken);
}
