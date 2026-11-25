using MyExpenses.Domain.Enums;

namespace MyExpenses.Application.Movements;

public record MovementResponse(
    int Id,
    decimal Amount,
    DateTime Date,
    string Description,
    string? Notes,
    MovementType MovementType,
    PaymentMethod PaymentMethod,
    int CategoryId,
    string CategoryName);