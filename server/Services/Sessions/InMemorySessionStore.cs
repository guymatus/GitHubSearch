using System.Collections.Concurrent;
using GitHubSearch.Api.Models;

namespace GitHubSearch.Api.Services.Sessions;

public sealed class InMemorySessionStore : ISessionStore
{
    private readonly ConcurrentDictionary<string, UserSession> _sessions = new();

    public UserSession GetOrCreateSession(string userId)
    {
        return _sessions.GetOrAdd(userId, key => new UserSession(key));
    }

    public IReadOnlyCollection<RepositoryDto> GetBookmarks(string userId)
    {
        return GetOrCreateSession(userId).Bookmarks;
    }

    public bool TryAddBookmark(string userId, RepositoryDto repository)
    {
        var session = GetOrCreateSession(userId);
        return session.AddBookmark(repository);
    }

    public bool RemoveBookmark(string userId, long repositoryId)
    {
        var session = GetOrCreateSession(userId);
        return session.RemoveBookmark(repositoryId);
    }
}
