using Microsoft.EntityFrameworkCore;
using MyExpenses.Application.Reports;
using MyExpenses.Infrastructure.Persistence;

namespace MyExpenses.Infrastructure.Services;

public class ReportService(MyExpensesDbContext db) : IReportService
{
    public async Task<IReadOnlyList<MonthlySummaryItem>> GetMonthlySummaryAsync(int year, int month, CancellationToken cancellationToken)
    {
        const int currentUserId = 1;

        return await db.Database
            .SqlQuery<MonthlySummaryItem>(
            $"EXEC dbo.usp_GetMonthlySummary @UserId = {currentUserId}, @Year = {year}, @Month = {month}")
            .ToListAsync(cancellationToken);
    }
}
