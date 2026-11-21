namespace MyExpenses.Application.Common;

public class ConflictException(string message) : Exception(message);