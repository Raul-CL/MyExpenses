namespace MyExpenses.Domain.Entities;

public class Budget(
    int year,
    int month,
    decimal limit,
    int categoryId,
    int userId)
{
    public int Id { get; private set; }
    public int Year { get; } = year > 0
        ? year
        : throw new ArgumentOutOfRangeException(nameof(year), "Año debe de ser mayor a 0");
    public int Month { get; } = month is >= 1 and <= 12 
        ? month
        : throw new ArgumentOutOfRangeException(nameof(month), "Mes debe de ser un valor entre 1 y 12");
    public decimal Limit { get; } = limit > 0
        ? limit
        : throw new ArgumentOutOfRangeException(nameof(limit), "Limite debe de ser mayor a 0");
    public int CategoryId { get; } = categoryId > 0
        ? categoryId
        : throw new ArgumentOutOfRangeException(nameof(categoryId), "Categoria Id debe de ser mayor a 0");
    public int UserId { get; } = userId > 0
        ? userId
        : throw new ArgumentOutOfRangeException(nameof(userId), "Usuario Id debe de ser mayor a 0");
}
