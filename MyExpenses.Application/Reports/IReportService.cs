namespace MyExpenses.Application.Reports;

public interface IReportService
{
    Task<IReadOnlyList<MonthlySummaryItem>> GetMonthlySummaryAsync(int year, int month, CancellationToken cancellationToken);
}
