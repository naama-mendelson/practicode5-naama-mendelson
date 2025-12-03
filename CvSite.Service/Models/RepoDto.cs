namespace CvSite.Service.Models
{
    public class RepoDto
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? Description { get; set; }
        public string? Language { get; set; }
        public int StargazersCount { get; set; }
        public int PullRequestsCount { get; set; } // <<<<<<<< שורה חדשה זו
        public DateTime LastCommitDate { get; set; }
    }
}