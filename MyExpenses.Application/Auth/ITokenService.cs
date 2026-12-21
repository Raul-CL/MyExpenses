using MyExpenses.Domain.Entities;

namespace MyExpenses.Application.Auth;

public interface ITokenService
{
    LoginResponse CreateToken(User user);
}