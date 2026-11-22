using MyExpenses.Domain.Enums;

namespace MyExpenses.Application.Movements;

public record MovementFilter(
    DateTime? From,
    DateTime? To,
    int? CategoryId,
    MovementType? MovementType,
    PaymentMethod? PaymentMethod);