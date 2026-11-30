using GitHubPortfolio.Service.models;
using Microsoft.AspNetCore.Mvc;

namespace GitHubPortfolio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public SearchController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    [HttpGet]
    public async Task<ActionResult<List<RepositoryInfo>>> Search(
        [FromQuery] string? name,
        [FromQuery] string? language,
        [FromQuery] string? userName)
    {
        try
        {
            var repos = await _gitHubService.SearchRepositories(name, language, userName);
            return Ok(repos);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}