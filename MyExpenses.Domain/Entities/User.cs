namespace MyExpenses.Domain.Entities;

public class User(string name, string email, string password)
{
    public int Id { get; set; }
    public string Name { get; } = string.IsNullOrWhiteSpace(name)
        ? name
        : throw new ArgumentException(nameof(name), "El nombre es obligatorio");
    public string Email { get; } = string.IsNullOrWhiteSpace(email)
        ? email
        : throw new ArgumentException(nameof(email), "El email es obligatorio");
    public string Password { get; } = string.IsNullOrWhiteSpace(password)
        ? password
        : throw new ArgumentException(nameof(password), "El password es obligatorio");
}
