// GitHubPortfolio.Service/GitHubService.cs - קוד סופי ומתוקן
using Microsoft.Extensions.Options;
using Octokit;
using System.Collections.Generic;
using System.Linq;
using System.Text; 
using System.Threading.Tasks;

namespace GitHubPortfolio.Service
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly string _username;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            var githubOptions = options.Value;
            _username = githubOptions.Username;
            
            var productHeaderValue = new ProductHeaderValue("GitHubPortfolioApp");
            var credentials = new Credentials(githubOptions.Token);
            
            _client = new GitHubClient(productHeaderValue)
            {
                Credentials = credentials
            };
        }

        public async Task<List<RepositoryPortfolioItem>> GetPortfolioAsync()
        {
            var repos = await _client.Repository.GetAllForCurrent();
            var portfolioItems = new List<RepositoryPortfolioItem>();
            
            foreach (var repo in repos)
            {
                var item = new RepositoryPortfolioItem
                {
                    Name = repo.Name,
                    HtmlUrl = repo.HtmlUrl,
                    Stars = repo.StargazersCount,
                    WebsiteUrl = repo.Homepage,
                };

                try
                {
                    var commitRequest = new ApiOptions { PageSize = 1, PageCount = 1 };
                    var commits = await _client.Repository.Commit.GetAll(repo.Id, commitRequest);
                    item.LastCommit = commits.FirstOrDefault()?.Commit.Author.Date.DateTime;
                }
                catch { }

                var languages = await _client.Repository.GetAllLanguages(repo.Id);
                item.Languages = languages.Select(l => l.Name).ToList();

                var pullRequestRequest = new PullRequestRequest { State = ItemStateFilter.All };
                var pullRequests = await _client.PullRequest.GetAllForRepository(repo.Id, pullRequestRequest);
                item.TotalPullRequests = pullRequests.Count;

                portfolioItems.Add(item);
            }

            return portfolioItems;
        }

        // --- הפונקציה SearchRepositoriesAsync המתוקנת באמצעות קונסטרוקטור ---
        public async Task<IReadOnlyList<Repository>> SearchRepositoriesAsync(string repoName, string language, string username)
        {
            var queryBuilder = new StringBuilder();

            if (!string.IsNullOrEmpty(repoName))
            {
                queryBuilder.Append($"{repoName} in:name,description ");
            }
            
            if (!string.IsNullOrEmpty(language))
            {
                queryBuilder.Append($"language:{language} ");
            }
            
            if (!string.IsNullOrEmpty(username))
            {
                queryBuilder.Append($"user:{username} ");
            }
            
            var finalQuery = queryBuilder.ToString().Trim();

            if (string.IsNullOrEmpty(finalQuery))
            {
                finalQuery = "stars:>1"; // ברירת מחדל
            }

            // יצירת האובייקט באמצעות הקונסטרוקטור שמקבל את השאילתה כפרמטר
            var request = new SearchRepositoriesRequest(finalQuery);

            var result = await _client.Search.SearchRepo(request);
            return result.Items;
        }
    }
}