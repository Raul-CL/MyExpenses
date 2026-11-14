using MyExpenses.Domain.Enums;

namespace MyExpenses.Domain.Entities;

public class Movement(
    decimal amount,
    DateTime date,
    string description,
    string? notes,
    MovementType movementType,
    PaymentMethod paymentMethod,
    int categoryId,
    int userId)
{
    public int Id { get; private set; }
    public decimal Amount { get; private set; } = amount > 0
        ? amount
        : throw new ArgumentOutOfRangeException(nameof(amount), "El monto no puede ser menor o igual a 0.");
    public DateTime Date { get; private set; } = date != default
        ? date
        : throw new ArgumentOutOfRangeException(nameof(date), "Fecha no valida.");
    public string Description { get; private set; } = string.IsNullOrWhiteSpace(description)
        ? throw new ArgumentException("Descripcion es obligatorio.", nameof(description))
        : description;
    public string? Notes { get; private set; } = notes;
    public MovementType MovementType { get; private set; } = Enum.IsDefined(movementType)
        ? movementType
        : throw new ArgumentOutOfRangeException(nameof(movementType), "Tipo de movimiento no válido.");
    public PaymentMethod PaymentMethod { get; private set; } = Enum.IsDefined(paymentMethod)
        ? paymentMethod
        : throw new ArgumentOutOfRangeException(nameof(paymentMethod), "Tipo de pago no válido.");
    public int CategoryId { get; private set; } = categoryId > 0
        ? categoryId
        : throw new ArgumentOutOfRangeException(nameof(categoryId), "Id de categoria invalida.");
    public int UserId { get; private set; } = userId > 0 
        ? userId
        : throw new ArgumentOutOfRangeException(nameof(userId), "Id de usuario invalido.");
}
