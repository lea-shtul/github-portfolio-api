using GitHubPortfolio.Api;
using GitHubPortfolio.Service.models;
using Microsoft.Extensions.Caching.Memory;

public class CachedGitHubService : IGitHubService
{
    private readonly IGitHubService _gitHubService;
    private readonly IMemoryCache _memoryCache;

    private const string userPortfolioKey = "userPortfolioKey";

    // אורזים יחד את הרשימה ואת "חותמת הפעולה האחרונה" שהייתה בזמן השליפה
    private record CachedPortfolio(List<RepositoryInfo> Repositories, DateTimeOffset? LastActivity);

    public CachedGitHubService(IGitHubService gitHubService, IMemoryCache memoryCache)
    {
        _gitHubService = gitHubService;
        _memoryCache = memoryCache;
    }

    public async Task<List<RepositoryInfo>> GetPortfolio()
    {
        var lastActivity = await _gitHubService.GetLastActivityDate();

        if (_memoryCache.TryGetValue(userPortfolioKey, out CachedPortfolio? cached)
            && cached!.LastActivity == lastActivity)
            return cached.Repositories;

        var repositories = await _gitHubService.GetPortfolio();
        _memoryCache.Set(userPortfolioKey, new CachedPortfolio(repositories, lastActivity));
        return repositories;
    }

    public Task<DateTimeOffset?> GetLastActivityDate()
        => _gitHubService.GetLastActivityDate();

    public Task<List<RepositoryInfo>> SearchRepositories(string name = "", string language = "", string userName = "")
        => _gitHubService.SearchRepositories(name, language, userName);
}