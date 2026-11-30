using GitHubPortfolio.Api;
using GitHubPortfolio.Service.models;
using Octokit;

namespace GitHubPortfolio.Service.Services;

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _client;

    public GitHubService(string? token)
    {
        _client = new GitHubClient(new ProductHeaderValue("GitHubPortfolio"));

        if (!string.IsNullOrEmpty(token))
            _client.Credentials = new Credentials(token);
    }

    public async Task<List<RepositoryInfo>> GetPortfolio()
    {
        var repos = await _client.Repository.GetAllForCurrent(new RepositoryRequest
        {
            Visibility = RepositoryRequestVisibility.Public,
            Affiliation = RepositoryAffiliation.Owner
        });

        var result = new List<RepositoryInfo>();
        foreach (var repo in repos)
            result.Add(await MapFullAsync(repo));

        return result;
    }

    public async Task<List<RepositoryInfo>> SearchRepositories(
        string? name, string? language, string? userName)
    {
        var terms = new List<string>();
        if (!string.IsNullOrWhiteSpace(name))
            terms.Add($"{name} in:name");
        if (!string.IsNullOrWhiteSpace(language))
            terms.Add($"language:\"{language}\"");
        if (!string.IsNullOrWhiteSpace(userName))
            terms.Add($"user:{userName}");

        if (terms.Count == 0)
            throw new ArgumentException("יש להזין לפחות פילטר אחד לחיפוש");

        var request = new SearchRepositoriesRequest(string.Join(" ", terms));

        try
        {
            var searchResult = await _client.Search.SearchRepo(request);
            return searchResult.Items.Select(MapBasic).ToList();
        }
        catch (ApiValidationException)
        {
            return new List<RepositoryInfo>();
        }
    }

    private static RepositoryInfo MapBasic(Repository repo) => new()
    {
        Name = repo.Name,
        Languages = repo.Language is null ? new() : new() { repo.Language },
        LastCommitDate = repo.PushedAt,
        Stars = repo.StargazersCount,
        HomepageUrl = repo.Homepage,
        HtmlUrl = repo.HtmlUrl
    };

    private async Task<RepositoryInfo> MapFullAsync(Repository repo)
    {
        var owner = repo.Owner.Login;
        var info = MapBasic(repo);

        var languages = await _client.Repository.GetAllLanguages(owner, repo.Name);
        info.Languages = languages.Select(l => l.Name).ToList();

        var pulls = await _client.PullRequest.GetAllForRepository(
            owner, repo.Name, new PullRequestRequest { State = ItemStateFilter.All });
        info.PullRequestsCount = pulls.Count;

        return info;
    }

    public async Task<DateTimeOffset?> GetLastActivityDate()
    {
        var login = (await _client.User.Current()).Login;

        var events = await _client.Activity.Events.GetAllUserPerformed(
            login, new ApiOptions { PageSize = 1, PageCount = 1 });

        return events.FirstOrDefault()?.CreatedAt;
    }
}