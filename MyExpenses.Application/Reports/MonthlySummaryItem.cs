namespace MyExpenses.Application.Reports;

public record MonthlySummaryItem(
    int CategoryId,
    string CategoryName,
    decimal Total, 
    int MovementCount,
    decimal Percentage);