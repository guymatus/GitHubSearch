using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GitHubSearch.Api.Models;
using GitHubSearch.Api.Services.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GitHubSearch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class BookmarksController : ControllerBase
{
    private readonly ISessionStore _sessionStore;

    public BookmarksController(ISessionStore sessionStore)
    {
        _sessionStore = sessionStore;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<RepositoryDto>), StatusCodes.Status200OK)]
    public IActionResult GetBookmarks()
    {
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
             ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
             ?? throw new InvalidOperationException("Missing subject claim");

        var bookmarks = _sessionStore.GetBookmarks(userId);
        return Ok(bookmarks);
    }

    [HttpPost]
    [ProducesResponseType(typeof(IReadOnlyCollection<RepositoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult AddBookmark([FromBody] RepositoryDto repository)
    {
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
             ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
             ?? throw new InvalidOperationException("Missing subject claim");

        var added = _sessionStore.TryAddBookmark(userId, repository);
        if (!added)
        {
            return Conflict("Repository already bookmarked.");
        }

        return Ok(_sessionStore.GetBookmarks(userId));
    }

    [HttpDelete("{repositoryId:long}")]
    [ProducesResponseType(typeof(IReadOnlyCollection<RepositoryDto>), StatusCodes.Status200OK)]
    public IActionResult RemoveBookmark(long repositoryId)
    {
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
             ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
             ?? throw new InvalidOperationException("Missing subject claim");

        _sessionStore.RemoveBookmark(userId, repositoryId);
        return Ok(_sessionStore.GetBookmarks(userId));
    }
}
