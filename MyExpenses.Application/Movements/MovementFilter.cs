using MyExpenses.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MyExpenses.Application.Movements;

public record MovementFilter(
    DateTime? From,
    DateTime? To,
    int? CategoryId,
    MovementType? MovementType,
    PaymentMethod? PaymentMethod,
    [Range(1, int.MaxValue)] int Page = 1,
    [Range(1, 100)] int PageSize = 20);