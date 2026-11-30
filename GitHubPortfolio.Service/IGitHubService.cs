
using GitHubPortfolio.Service.models;

namespace GitHubPortfolio.Api
{
    public interface IGitHubService
    {

        Task<List<RepositoryInfo>> GetPortfolio();
        Task<List<RepositoryInfo>> SearchRepositories(string name="",string language="",string userName="");
        Task<DateTimeOffset?> GetLastActivityDate();



    }
}
