
using Microsoft.Extensions.Caching.Memory;
using Octokit;
using CVSiteA.Models;

namespace CVSiteA.Services
{
    public class GitHubServiceCacheDecorator : IGitHubService
    {
        private readonly IGitHubService _inner;
        private readonly IMemoryCache _cache;

        public GitHubServiceCacheDecorator(
            IGitHubService inner,
            IMemoryCache cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public Task<string> GetMyUsername()
        {
            return _inner.GetMyUsername();
        }

        public Task<IReadOnlyList<Repository>> GetRepositories()
        {
            return _inner.GetRepositories();
        }

        public Task<IReadOnlyList<Repository>> SearchRepositories(
            string? repositoryName,
            string? language,
            string? username)
        {
            return _inner.SearchRepositories(
                repositoryName,
                language,
                username);
        }

        public async Task<List<RepositoryInfo>> GetPortfolio()
        {
            var portfolio = await _cache.GetOrCreateAsync(
                "GitHubPortfolio",
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(5);

                    return await _inner.GetPortfolio();
                });

            return portfolio ?? new List<RepositoryInfo>();
        }
    }
}
