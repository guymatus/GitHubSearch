namespace GitHubSearch.Api.Contracts.Auth;

public sealed record LoginResponse(string Token, DateTime ExpiresAtUtc, string Email, string DisplayName);
