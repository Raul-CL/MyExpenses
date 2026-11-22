using MyExpenses.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MyExpenses.Application.Movements;

public record CreateMovementRequest(
    [Range(0.01, 999_999_999, ErrorMessage = "El monto debe de ser mayor a 0")]
    decimal Amount,

    DateTime Date,

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(200)]
    string Description,

    [StringLength(500)]
    string? Notes,

    [EnumDataType(typeof(MovementType), ErrorMessage = "Tipo de movimiento no válido.")]
    MovementType MovementType,

    [EnumDataType(typeof(PaymentMethod), ErrorMessage = "Método de pago no válido.")]
    PaymentMethod PaymentMethod,

    [Range(1, int.MaxValue, ErrorMessage = "La categoría es obligatoria.")]
    int CategoryId);