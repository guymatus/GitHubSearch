using GitHubSearch.Api.Models;
using GitHubSearch.Api.Services.GitHub;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GitHubSearch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class RepositoriesController : ControllerBase
{
    private readonly IGitHubSearchService _gitHubSearchService;

    public RepositoriesController(IGitHubSearchService gitHubSearchService)
    {
        _gitHubSearchService = gitHubSearchService;
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(IReadOnlyList<RepositoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] string query, CancellationToken cancellationToken)
    {
        var repositories = await _gitHubSearchService.SearchRepositoriesAsync(query, cancellationToken);
        return Ok(repositories);
    }
}
