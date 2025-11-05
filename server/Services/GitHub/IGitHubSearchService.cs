using GitHubSearch.Api.Models;

namespace GitHubSearch.Api.Services.GitHub;

public interface IGitHubSearchService
{
    Task<IReadOnlyList<RepositoryDto>> SearchRepositoriesAsync(string query, CancellationToken cancellationToken);
}
