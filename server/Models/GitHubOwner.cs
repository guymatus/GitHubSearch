using System.Text.Json.Serialization;

namespace GitHubSearch.Api.Models;

public sealed record GitHubOwner(
    [property: JsonPropertyName("login")] string Login,
    [property: JsonPropertyName("avatar_url")] string AvatarUrl,
    [property: JsonPropertyName("html_url")] string ProfileUrl
);
