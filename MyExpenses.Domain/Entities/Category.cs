namespace MyExpenses.Domain.Entities;

public class Category(string name, string? description, int? userId)
{
    public int Id { get; private set; }
    public string Name { get; } = string.IsNullOrWhiteSpace(name)
        ? throw new ArgumentException("El name es obligatorio", nameof(name))
        : name;
    public string? Description { get; } = description;
    public int? UserId { get; } = userId > 0 
        ? userId 
        : throw new ArgumentOutOfRangeException(nameof(userId), "Id de categoria invalida."); 
}
