using Microsoft.AspNetCore.Mvc;
using MyExpenses.Application.Movements;

namespace MyExpenses.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MovementsController(IMovementService movementService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MovementResponse>>> GetAll(
        [FromQuery] MovementFilter filter, CancellationToken cancellationToken)
    {
        var movements = await movementService.GetAllAsync(filter, cancellationToken);
        return Ok(movements);
    }
}
