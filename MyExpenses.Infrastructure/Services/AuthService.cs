using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyExpenses.Application.Auth;
using MyExpenses.Application.Common;
using MyExpenses.Domain.Entities;
using MyExpenses.Infrastructure.Persistence;


namespace MyExpenses.Infrastructure.Services;

public class AuthService(MyExpensesDbContext db, IPasswordHasher<User> passwordHasher, ITokenService tokenService) : IAuthService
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

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        const string invalidCredentials = "Correo o contraseña incorrectos.";

        var email = request.Email.Trim().ToLowerInvariant();

        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        if (user is null)
            throw new UnauthorizedException(invalidCredentials);

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedException(invalidCredentials);

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.UpdatePasswordHash(passwordHasher.HashPassword(user, request.Password));
            await db.SaveChangesAsync(cancellationToken);
        }

        return tokenService.CreateToken(user);
    }
}
