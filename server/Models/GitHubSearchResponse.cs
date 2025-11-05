using System.Text.Json.Serialization;

namespace GitHubSearch.Api.Models;

public sealed record GitHubSearchResponse
{
    [JsonPropertyName("total_count")]
    public int TotalCount { get; init; }

    [JsonPropertyName("incomplete_results")]
    public bool IncompleteResults { get; init; }

    [JsonPropertyName("items")]
    public IReadOnlyList<GitHubRepository> Items { get; init; } = Array.Empty<GitHubRepository>();
}
