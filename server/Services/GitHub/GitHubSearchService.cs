using System.Linq;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text.Json;
using GitHubSearch.Api.Models;
using Microsoft.Extensions.Logging;

namespace GitHubSearch.Api.Services.GitHub;

public sealed class GitHubSearchService : IGitHubSearchService
{
    private const string SearchEndpoint = "search/repositories";
    private readonly HttpClient _httpClient;
    private readonly ILogger<GitHubSearchService> _logger;

    public GitHubSearchService(HttpClient httpClient, ILogger<GitHubSearchService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IReadOnlyList<RepositoryDto>> SearchRepositoriesAsync(string query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Array.Empty<RepositoryDto>();
        }

        var requestUri = $"{SearchEndpoint}?q={Uri.EscapeDataString(query.Trim())}&per_page=30";
        using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        request.Headers.UserAgent.Add(new ProductInfoHeaderValue("GitHubSearchApp", "1.0"));
        request.Headers.Add("X-GitHub-Api-Version", "2022-11-28");

        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var reason = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning("GitHub search failed with status {StatusCode}: {Reason}", response.StatusCode, reason);
                throw new HttpRequestException($"GitHub API request failed with status {(int)response.StatusCode}.");
            }

            var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var searchResponse = await JsonSerializer.DeserializeAsync<GitHubSearchResponse>(
                responseStream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                cancellationToken);

            return searchResponse?.Items.Select(MapToDto).ToArray() ?? Array.Empty<RepositoryDto>();
        }
        catch (Exception ex) when (ex is not HttpRequestException)
        {
            _logger.LogError(ex, "Unexpected error while querying GitHub API");
            throw;
        }
    }

    private static RepositoryDto MapToDto(GitHubRepository repository)
    {
        return new RepositoryDto
        {
            Id = repository.Id,
            Name = repository.Name,
            FullName = repository.FullName,
            HtmlUrl = repository.HtmlUrl,
            Description = repository.Description,
            Stars = repository.Stars,
            Forks = repository.Forks,
            Language = repository.Language,
            OpenIssues = repository.OpenIssues,
            Owner = new RepositoryOwnerDto(
                repository.Owner.Login,
                repository.Owner.AvatarUrl,
                repository.Owner.ProfileUrl),
            Topics = repository.Topics?.ToArray() ?? Array.Empty<string>(),
            Watchers = repository.Watchers,
            Visibility = repository.Visibility,
            CreatedAt = repository.CreatedAt,
            UpdatedAt = repository.UpdatedAt
        };
    }
}
