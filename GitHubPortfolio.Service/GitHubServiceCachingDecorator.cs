// GitHubPortfolio.Service/GitHubServiceCachingDecorator.cs
using Microsoft.Extensions.Caching.Memory;
using Octokit;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GitHubPortfolio.Service
{
    /// <summary>
    /// Decorator class that adds caching functionality to IGitHubService.
    /// Caches the portfolio data to improve performance.
    /// </summary>
    public class GitHubServiceCachingDecorator : IGitHubService
    {
        private readonly IGitHubService _innerService;
        private readonly IMemoryCache _cache;
        
        private const string PortfolioCacheKey = "portfolio_cache";
        private const int CacheDurationMinutes = 30; // Cache for 30 minutes

        public GitHubServiceCachingDecorator(IGitHubService innerService, IMemoryCache cache)
        {
            _innerService = innerService;
            _cache = cache;
        }

        /// <summary>
        /// Gets portfolio with caching. Returns cached data if available, otherwise fetches from GitHub.
        /// </summary>
        public async Task<List<RepositoryPortfolioItem>> GetPortfolioAsync()
        {
            // Try to get from cache
            if (_cache.TryGetValue(PortfolioCacheKey, out List<RepositoryPortfolioItem>? cachedPortfolio) 
                && cachedPortfolio != null)
            {
                return cachedPortfolio;
            }

            // If not in cache, fetch from inner service
            var portfolio = await _innerService.GetPortfolioAsync();

            // Cache the result
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(CacheDurationMinutes));

            _cache.Set(PortfolioCacheKey, portfolio, cacheOptions);

            return portfolio;
        }

        /// <summary>
        /// Searches repositories - no caching for search results as they are dynamic.
        /// </summary>
        public async Task<IReadOnlyList<Repository>> SearchRepositoriesAsync(string repoName, string language, string username)
        {
            // Search results are not cached as they are dynamic and user-driven
            return await _innerService.SearchRepositoriesAsync(repoName, language, username);
        }

        /// <summary>
        /// Clears the portfolio cache. Useful when you want to refresh data.
        /// </summary>
        public void ClearPortfolioCache()
        {
            _cache.Remove(PortfolioCacheKey);
        }
    }
}
