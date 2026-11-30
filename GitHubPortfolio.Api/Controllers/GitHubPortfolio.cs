using GitHubPortfolio.Service.models;
using Microsoft.AspNetCore.Mvc;

namespace GitHubPortfolio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public PortfolioController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    [HttpGet]
    public async Task<ActionResult<List<RepositoryInfo>>> Get()
    {
        var repos = await _gitHubService.GetPortfolio();
        return Ok(repos);
    }
}