using System.Linq;
using GitHubSearch.Api.Models;

namespace GitHubSearch.Api.Services.Sessions;

public sealed class UserSession
{
    private readonly List<RepositoryDto> _bookmarks = new();

    public string UserId { get; }

    public IReadOnlyCollection<RepositoryDto> Bookmarks => _bookmarks.AsReadOnly();

    public UserSession(string userId)
    {
        UserId = userId;
    }

    public bool AddBookmark(RepositoryDto repository)
    {
        if (_bookmarks.Any(r => r.Id == repository.Id))
        {
            return false;
        }

        _bookmarks.Add(repository);
        return true;
    }

    public bool RemoveBookmark(long repositoryId)
    {
        var removed = _bookmarks.RemoveAll(r => r.Id == repositoryId);
        return removed > 0;
    }
}
