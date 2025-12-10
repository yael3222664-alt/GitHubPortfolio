// GitHubPortfolio.Api/Controllers/PortfolioController.cs
using GitHubPortfolio.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GitHubPortfolio.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IGitHubService _githubService;
        private readonly ILogger<PortfolioController> _logger;

        public PortfolioController(IGitHubService githubService, ILogger<PortfolioController> logger)
        {
            _githubService = githubService;
            _logger = logger;
        }

        /// <summary>
        /// Gets the user's GitHub portfolio (all repositories with detailed information).
        /// Results are cached for performance.
        /// </summary>
        /// <returns>List of repositories with languages, stars, commits, and pull request information</returns>
        [HttpGet("portfolio")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<RepositoryPortfolioItem>>> GetPortfolio()
        {
            try
            {
                _logger.LogInformation("Fetching portfolio from GitHub");
                var portfolio = await _githubService.GetPortfolioAsync();
                
                _logger.LogInformation($"Successfully fetched {portfolio.Count} repositories");
                return Ok(portfolio);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching portfolio");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "Error fetching portfolio", error = ex.Message });
            }
        }

        /// <summary>
        /// Searches public GitHub repositories with optional filters.
        /// All parameters are optional.
        /// </summary>
        /// <param name="repoName">Search by repository name</param>
        /// <param name="language">Filter by programming language</param>
        /// <param name="username">Filter by repository owner username</param>
        /// <returns>List of matching public repositories</returns>
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchRepositories(
            [FromQuery] string? repoName = null,
            [FromQuery] string? language = null,
            [FromQuery] string? username = null)
        {
            try
            {
                _logger.LogInformation($"Searching repositories: name={repoName}, language={language}, username={username}");
                
                var results = await _githubService.SearchRepositoriesAsync(repoName ?? "", language ?? "", username ?? "");
                
                _logger.LogInformation($"Found {results.Count} repositories matching criteria");
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching repositories");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "Error searching repositories", error = ex.Message });
            }
        }

        /// <summary>
        /// Clears the portfolio cache to force a fresh fetch from GitHub.
        /// Useful for testing or when you want immediate updates.
        /// </summary>
        [HttpPost("cache/clear")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ClearCache()
        {
            try
            {
                // Get the caching decorator and clear cache if it exists
                if (_githubService is GitHubServiceCachingDecorator decorator)
                {
                    decorator.ClearPortfolioCache();
                    _logger.LogInformation("Portfolio cache cleared successfully");
                    return Ok(new { message = "Cache cleared successfully" });
                }
                
                return Ok(new { message = "Service is not using caching" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing cache");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "Error clearing cache", error = ex.Message });
            }
        }
    }
}
