using Microsoft.AspNetCore.Mvc;
using MyExpenses.Application.Reports;
using System.ComponentModel.DataAnnotations;


namespace MyExpenses.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportsController(IReportService reportService) : ControllerBase
{
    // GET: api/<ReportsController>
    [HttpGet("monthly-summary")]
    public async Task<ActionResult<IReadOnlyList<MonthlySummaryItem>>> GetMonthlySummary(
        [FromQuery, Range(2000, 2100)] int year,
        [FromQuery, Range(1, 12)] int month,
        CancellationToken cancellationToken)
    {
        var summary = await reportService.GetMonthlySummaryAsync(year, month, cancellationToken);
        return Ok(summary);
    }
   
}