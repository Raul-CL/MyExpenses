namespace MyExpenses.Domain.Entities;

public class User(string name, string email, string passwordHash)
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.IsNullOrWhiteSpace(name)
        ? throw new ArgumentException("El nombre es obligatorio", nameof(name))
        : name;
    public string Email { get; private set; } = string.IsNullOrWhiteSpace(email)
        ? throw new ArgumentException("El email es obligatorio", nameof(email))
        : email;
    public string PasswordHash { get; private set; } = string.IsNullOrWhiteSpace(passwordHash)
        ? throw new ArgumentException("El password es obligatorio", nameof(passwordHash))
        : passwordHash;

    public void UpdatePasswordHash(string passwordHash)
    {
        PasswordHash = string.IsNullOrWhiteSpace(passwordHash)
            ? throw new ArgumentException("El hash es obligatorio", nameof(passwordHash))
            : passwordHash;
    }
}
