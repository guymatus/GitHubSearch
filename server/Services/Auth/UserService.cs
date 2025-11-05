using Microsoft.Extensions.Logging;

namespace GitHubSearch.Api.Services.Auth;

public sealed class UserService : IUserService
{
    private readonly IReadOnlyList<UserRecord> _users;
    private readonly ILogger<UserService> _logger;

    public UserService(ILogger<UserService> logger)
    {
        _logger = logger;
        _users = new List<UserRecord>
        {
            new("1", "demo@fintek.co.il", "Fintek Demo", "Fintek123!")
        };
    }

    public Task<UserProfile?> ValidateUserAsync(string email, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = _users.FirstOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));
        if (user is null)
        {
            _logger.LogInformation("Login failed for {Email}: user not found", email);
            return Task.FromResult<UserProfile?>(null);
        }

        if (!string.Equals(user.Password, password, StringComparison.Ordinal))
        {
            _logger.LogInformation("Login failed for {Email}: invalid credentials", email);
            return Task.FromResult<UserProfile?>(null);
        }

        return Task.FromResult<UserProfile?>(new UserProfile(user.Id, user.Email, user.DisplayName));
    }

    private sealed record UserRecord(string Id, string Email, string DisplayName, string Password);
}
