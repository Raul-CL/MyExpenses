namespace MyExpenses.Application.Movements;

public interface IMovementService
{
    Task<IReadOnlyList<MovementResponse>> GetAllAsync(MovementFilter filter, CancellationToken cancellationToken);
    Task<MovementResponse> CreateAsync(CreateMovementRequest request, CancellationToken cancellationToken);
}
