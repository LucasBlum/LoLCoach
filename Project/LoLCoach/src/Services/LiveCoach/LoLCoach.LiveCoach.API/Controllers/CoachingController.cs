using LoLCoach.LiveCoach.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LoLCoach.LiveCoach.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoachingController : ControllerBase
{
    private readonly IMediator _mediator;

    public CoachingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{region}/{gameName}/{tagLine}")]
    public async Task<IActionResult> GetLiveRecommendation(string region, string gameName, string tagLine)
    {
        var command = new GetLiveGameRecommendationCommand { GameName = gameName, TagLine = tagLine, Region = region };
        var result = await _mediator.Send(command);

        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpGet("builds/recommend")]
    public async Task<IActionResult> GetBuildRecommendation(
        [FromQuery] int champion,
        [FromQuery] string enemies,
        [FromQuery] string region)
    {
        var enemyIds = enemies
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList();

        var command = new GetBuildRecommendationCommand
        {
            ChampionId = champion,
            EnemyChampionIds = enemyIds,
            Region = region
        };

        var result = await _mediator.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }
}