namespace MyExpenses.Application.Common;

public class UnauthorizedException(string message) : Exception(message);