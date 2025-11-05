using GitHubSearch.Api.Services.Auth;

namespace GitHubSearch.Api.Services.Auth;

public interface ITokenService
{
    string CreateToken(UserProfile user, out DateTime expiresAtUtc);
}
