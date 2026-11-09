namespace MyExpenses.Domain.Entities;

public class Category(string name, string? description, int? userId)
{
    public int Id { get; set; }
    public string Name { get; } = string.IsNullOrWhiteSpace(name)
        ? name
        : throw new ArgumentException(nameof(name), "El name es obligatorio");
    public string? Description { get; } = description;
    public int? UserId { get; } = userId; 
}
