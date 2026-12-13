
using Microsoft.AspNetCore.Mvc;
using CVSiteA.Services;

namespace CVSiteA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {

        private readonly IGitHubService _githubService;

        public GitHubController(IGitHubService githubService)
        {
            _githubService = githubService;
        }

        [HttpGet("username")]
        public async Task<IActionResult> GetUsername()
        {
            var username = await _githubService.GetMyUsername();
            return Ok(username);
        }


        [HttpGet("repositories")]
        public async Task<IActionResult> GetRepositories()
        {
            var repositories = await _githubService.GetRepositories();
            return Ok(repositories.Select(r => r.Name));
        }

        [HttpGet("portfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            var portfolio = await _githubService.GetPortfolio();
            return Ok(portfolio);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchRepositories(
    [FromQuery] string? repositoryName,
    [FromQuery] string? language,
    [FromQuery] string? username)
        {
            var results = await _githubService.SearchRepositories(
                repositoryName,
                language,
                username);

            return Ok(results.Select(r => new
            {
                r.Name,
                r.HtmlUrl,
                r.Description,
                r.Language,
                r.StargazersCount
            }));
        }
    }
}
