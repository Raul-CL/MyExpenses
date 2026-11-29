using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyExpenses.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class AddMonthlySummaryProcedure : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
        CREATE OR ALTER PROCEDURE dbo.usp_GetMonthlySummary
            @UserId INT,
            @Year INT,
            @Month INT
        AS
        BEGIN
            SET NOCOUNT ON;

            DECLARE @Start date = DATEFROMPARTS(@Year, @Month, 1);
            DECLARE @End date = DATEADD(MONTH, 1, @Start);

            SELECT
                m.CategoryId,
                c.Name AS CategoryName,
                CONVERT(decimal(18,2), SUM(m.Amount)) AS Total,
                COUNT(*) AS MovementCount,
                CONVERT(decimal(5,2), SUM(m.Amount) * 100 / SUM(SUM(m.Amount)) OVER ()) AS Percentage
            FROM Movements AS m
            INNER JOIN Categories AS c ON c.Id = m.CategoryId
            WHERE m.MovementType = 2
                AND m.UserId = @UserId
                AND m.Date >= @Start
                AND m.Date < @End
            GROUP BY m.CategoryId, c.Name
            ORDER BY Total DESC;
        END
        """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_GetMonthlySummary;");
    }
}
