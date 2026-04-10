using LoLCoach.Analytics.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LoLCoach.Analytics.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChampionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ChampionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("top/{region}")]
    public async Task<IActionResult> GetTopChampions(string region, [FromQuery] string? role = null, [FromQuery] int limit = 10, [FromQuery] int minGames = 20)
    {
        var query = new GetTopChampionsQuery { Region = region, Role = role, Limit = limit, MinGames = minGames };
        var result = await _mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }
}