namespace GitHubSearch.Api.Models;

public sealed record RepositoryDto
{
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string HtmlUrl { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int Stars { get; init; }
    public int Forks { get; init; }
    public string? Language { get; init; }
    public int OpenIssues { get; init; }
    public RepositoryOwnerDto Owner { get; init; } = new(string.Empty, string.Empty, string.Empty);
    public IReadOnlyList<string> Topics { get; init; } = Array.Empty<string>();
    public int Watchers { get; init; }
    public string Visibility { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
