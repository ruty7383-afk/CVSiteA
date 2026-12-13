
using CVSiteA.Configuration;
using CVSiteA.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Octokit;
using System.Linq;

namespace CVSiteA.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        
        public GitHubService(
    IOptions<GitHubOptions> options)
        {
            var settings = options.Value;

            _client = new GitHubClient(
                new ProductHeaderValue("CVSiteA"))
            {
                Credentials = new Credentials(settings.Token)
            };
            
        }
        public async Task<string> GetMyUsername()
        {
            var user = await _client.User.Current();
            return user.Login;
        }


        public async Task<IReadOnlyList<Repository>> GetRepositories()
        {
            var repositories = await _client.Repository.GetAllForCurrent();

            return repositories;
        }

        public async Task<IReadOnlyDictionary<string, long>> GetRepositoryLanguages(
    long repositoryId)
        {
            var languages = await _client.Repository.GetAllLanguages(repositoryId);
            return languages.ToDictionary(
                language => language.Name,
                language => language.NumberOfBytes);
        }

        public async Task<(string? Message, DateTime? Date)> GetLastCommitInfo(long repositoryId)
        {
            var options = new ApiOptions
            {
                PageSize = 1,
                PageCount = 1
            };

            var commits = await _client.Repository.Commit.GetAll(
                repositoryId, options);

            var lastCommit = commits.FirstOrDefault();

            return (
                lastCommit?.Commit.Message,
                lastCommit?.Commit.Author?.Date.DateTime
            );
        }
        public async Task<int> GetPullRequestsCount(
    string owner,
    string repositoryName)
        {
            var pullRequests = await _client.PullRequest.GetAllForRepository(
                owner,
                repositoryName,
                new PullRequestRequest
                {
                    State = ItemStateFilter.All
                });

            return pullRequests.Count;
        }
        public async Task<List<RepositoryInfo>> GetPortfolio()
        {
            
            var repositories = await GetRepositories();
            var result = new List<RepositoryInfo>();

            foreach (var repo in repositories)
            {
                var languages = await GetRepositoryLanguages(repo.Id);
                var lastCommit = await GetLastCommitInfo(repo.Id);
                var pullRequestsCount = await GetPullRequestsCount(
                    repo.Owner.Login,
                    repo.Name);

                result.Add(new RepositoryInfo
                {
                    Name = repo.Name,
                    Url = repo.HtmlUrl,
                    Stars = repo.StargazersCount,
                    Homepage = repo.Homepage,
                    Languages = languages.ToDictionary(
                        x => x.Key,
                        x => x.Value),
                    LastCommitMessage = lastCommit.Message,
                    LastCommitDate = lastCommit.Date,
                    PullRequestsCount = pullRequestsCount
                });
            }
           

            return result;
        }
        public async Task<string?> GetLatestActivityId()
        {
            var username = await GetMyUsername();

            var events = await _client.Activity.Events.GetAllUserPerformed(
                username,
                new ApiOptions
                {
                    PageSize = 1,
                    PageCount = 1
                });

            return events.FirstOrDefault()?.Id;
        }
        public async Task<IReadOnlyList<Repository>> SearchRepositories(
    string? repositoryName,
    string? language,
    string? username)
        {
            var queryParts = new List<string>();

            if (!string.IsNullOrWhiteSpace(repositoryName))
                queryParts.Add(repositoryName);

            if (!string.IsNullOrWhiteSpace(language))
                queryParts.Add($"language:{language}");

            if (!string.IsNullOrWhiteSpace(username))
                queryParts.Add($"user:{username}");

            if (queryParts.Count == 0)
                throw new ArgumentException("At least one search parameter is required.");
            queryParts.Add("is:public");
            var request = new SearchRepositoriesRequest(
                string.Join(" ", queryParts));

            var result = await _client.Search.SearchRepo(request);

            return result.Items;
        }
    }
}
