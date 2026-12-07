using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyExpenses.Application.Auth;
using MyExpenses.Application.Common;
using MyExpenses.Domain.Entities;
using MyExpenses.Infrastructure.Persistence;


namespace MyExpenses.Infrastructure.Services;

public class AuthService(MyExpensesDbContext db, IPasswordHasher<User> passwordHasher) : IAuthService
{
    public async Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var exists = await db.Users.AnyAsync(u => u.Email == email, cancellationToken);
        if (exists)
            throw new ConflictException("Ya existe una cuenta con ese correo.");

        var passwordHash = passwordHasher.HashPassword(null!, request.Password);

        var user = new User(request.Name, email, passwordHash);

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return new UserResponse(user.Id, user.Name, user.Email);
    }
}
