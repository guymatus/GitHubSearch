using System.Text.Json.Serialization;

namespace GitHubSearch.Api.Models;

public sealed record GitHubRepository
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("full_name")]
    public string FullName { get; init; } = string.Empty;

    [JsonPropertyName("html_url")]
    public string HtmlUrl { get; init; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("stargazers_count")]
    public int Stars { get; init; }

    [JsonPropertyName("forks_count")]
    public int Forks { get; init; }

    [JsonPropertyName("language")]
    public string? Language { get; init; }

    [JsonPropertyName("open_issues_count")]
    public int OpenIssues { get; init; }

    [JsonPropertyName("owner")]
    public GitHubOwner Owner { get; init; } = new("", "", "");

    [JsonPropertyName("topics")]
    public IReadOnlyList<string> Topics { get; init; } = Array.Empty<string>();

    [JsonPropertyName("watchers_count")]
    public int Watchers { get; init; }

    [JsonPropertyName("visibility")]
    public string Visibility { get; init; } = string.Empty;

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; init; }

    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; init; }
}
