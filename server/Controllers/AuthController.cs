using GitHubSearch.Api.Contracts.Auth;
using GitHubSearch.Api.Services.Auth;
using Microsoft.AspNetCore.Mvc;

namespace GitHubSearch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ITokenService _tokenService;

    public AuthController(IUserService userService, ITokenService tokenService)
    {
        _userService = userService;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await _userService.ValidateUserAsync(request.Email, request.Password, cancellationToken);
        if (user is null)
        {
            return Unauthorized();
        }

        var token = _tokenService.CreateToken(user, out var expiresAtUtc);
        return Ok(new LoginResponse(token, expiresAtUtc, user.Email, user.DisplayName));
    }
}
