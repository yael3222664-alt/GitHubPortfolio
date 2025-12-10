// GitHubPortfolio.Service/RepositoryPortfolioItem.cs
namespace GitHubPortfolio.Service
{
    public class RepositoryPortfolioItem
    {
        public string Name { get; set; } = null!;
        public string HtmlUrl { get; set; } = null!;
        public string? WebsiteUrl { get; set; }
        public List<string> Languages { get; set; } = new List<string>();
        public int Stars { get; set; }
        public int TotalPullRequests { get; set; }
        public DateTime? LastCommit { get; set; }
    }
}