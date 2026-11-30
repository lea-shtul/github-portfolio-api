using System;
using System.Collections.Generic;
using System.Text;

namespace GitHubPortfolio.Service.models
{
    public class RepositoryInfo
    {

        public string Name { get; set; } = string.Empty;
        public List<string> Languages { get; set; } = new();
        public DateTimeOffset? LastCommitDate { get; set; }
        public int Stars { get; set; }
        public int PullRequestsCount { get; set; }
        public string? HomepageUrl { get; set; }
        public string HtmlUrl { get; set; } = string.Empty;
    }
}
