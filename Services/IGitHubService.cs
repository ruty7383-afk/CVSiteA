using Octokit;
using CVSiteA.Models;

namespace CVSiteA.Services
{
    public interface IGitHubService
    {
        Task<string> GetMyUsername();

        Task<IReadOnlyList<Repository>> GetRepositories();

        Task<List<RepositoryInfo>> GetPortfolio();

        Task<string?> GetLatestActivityId();

        Task<IReadOnlyList<Repository>> SearchRepositories(
            string? repositoryName,
            string? language,
            string? username);
    }
}