using GitHubSearch.Api.Models;

namespace GitHubSearch.Api.Services.Sessions;

public interface ISessionStore
{
    UserSession GetOrCreateSession(string userId);

    IReadOnlyCollection<RepositoryDto> GetBookmarks(string userId);

    bool TryAddBookmark(string userId, RepositoryDto repository);

    bool RemoveBookmark(string userId, long repositoryId);
}
