// GitHubPortfolio.Service/IGitHubService.cs
using Octokit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GitHubPortfolio.Service
{
    public interface IGitHubService
    {
        // מחזירה את נתוני הפורטפוליו האישי המפורטים (משמשת עם Caching)
        Task<List<RepositoryPortfolioItem>> GetPortfolioAsync();
        
        // מחזירה רשימת רפוס ציבוריים לפי קריטריוני חיפוש (ללא Caching)
        Task<IReadOnlyList<Repository>> SearchRepositoriesAsync(string repoName, string language, string username);
    }
}