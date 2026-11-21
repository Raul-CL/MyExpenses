namespace MyExpenses.Domain.Entities;

public class Category(string name, string? description, int? userId)
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.IsNullOrWhiteSpace(name)
        ? throw new ArgumentException("El name es obligatorio", nameof(name))
        : name;
    public string? Description { get; private set; } = description;
    public int? UserId { get; private set; } = userId is null or > 0
        ? userId
        : throw new ArgumentOutOfRangeException(nameof(userId), "Id de usuario inválido.");
    public void Update(string name, string? description)
    {
        Name = string.IsNullOrWhiteSpace(name)
            ? throw new ArgumentException("El nombre es obligatorio", nameof(name))
            : name;
        Description = description;
    }
}
