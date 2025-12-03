using CvSite.Service.Models;

namespace CvSite.Service
{
    // הממשק של השירות
    public interface IGitHubService
    {
        // 1. הפונקציה לשליפת הפורטפוליו האישי
        Task<IEnumerable<RepoDto>> GetRepositoriesAsync(string username);

        // 2. <<<<<<<< הפונקציה החדשה לחיפוש (SearchRepositories)
        Task<IEnumerable<RepoDto>> SearchRepositoriesAsync(string? repoName, string? language, string? username);
    }
}