
namespace CVSiteA.Models
{
    public class RepositoryInfo
    {
        public string Name { get; set; } = "";
        public string Url { get; set; } = "";
        public int Stars { get; set; }
        public string? Homepage { get; set; }
        public Dictionary<string, long> Languages { get; set; } = new();
        public string? LastCommitMessage { get; set; }
        public DateTime? LastCommitDate { get; set; }
        public int PullRequestsCount { get; set; }
    }
}
