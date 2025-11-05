namespace GitHubSearch.Api.Services.Auth;

public interface IUserService
{
    Task<UserProfile?> ValidateUserAsync(string email, string password, CancellationToken cancellationToken);
}
