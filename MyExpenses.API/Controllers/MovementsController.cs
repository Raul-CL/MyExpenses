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

    [HttpPost]
    public async Task<ActionResult<MovementResponse>> Create(CreateMovementRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var movement = await movementService.CreateAsync(request, cancellationToken);
            return Created($"api/movements/{movement.Id}", movement);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails { Title = "Datos inválidos", Detail = ex.Message, Status = 400 });
        }
    }
}
