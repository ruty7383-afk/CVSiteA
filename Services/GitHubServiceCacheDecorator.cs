
using Microsoft.Extensions.Caching.Memory;
using Octokit;
using CVSiteA.Models;

namespace CVSiteA.Services
{
    public class GitHubServiceCacheDecorator : IGitHubService
    {
        private readonly IGitHubService _inner;
        private readonly IMemoryCache _cache;

        private const string CacheKey = "GitHubPortfolio";

        private class CachedPortfolio
        {
            public List<RepositoryInfo> Portfolio { get; set; } = new();
            public string? LastActivityId { get; set; }
        }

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

        public Task<string?> GetLatestActivityId()
        {
            return _inner.GetLatestActivityId();
        }

        public async Task<List<RepositoryInfo>> GetPortfolio()
        {
            var latestActivityId = await _inner.GetLatestActivityId();

            var portfolio = await _cache.GetOrCreateAsync(
                CacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(5);

                    return new CachedPortfolio
                    {
                        Portfolio = await _inner.GetPortfolio(),
                        LastActivityId = latestActivityId
                    };
                });

            if (portfolio == null)
                return new List<RepositoryInfo>();

            if (portfolio.LastActivityId != latestActivityId)
            {
                portfolio = new CachedPortfolio
                {
                    Portfolio = await _inner.GetPortfolio(),
                    LastActivityId = latestActivityId
                };

                _cache.Set(
                    CacheKey,
                    portfolio,
                    TimeSpan.FromMinutes(5));
            }

            return portfolio.Portfolio;
        }
    }
}
