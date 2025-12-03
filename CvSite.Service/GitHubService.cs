using Octokit;
using CvSite.Service.Models;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Caching.Memory;
using System.Linq; 

namespace CvSite.Service
{
    // המחלקה מיישמת את הממשק IGitHubService
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _githubClient;
        private readonly GitHubSettings _settings;
        private readonly IMemoryCache _cache;
        private const string CacheKey = "UserPortfolio";

        // הקונסטרוקטור
        public GitHubService(IOptions<GitHubSettings> settings, IMemoryCache cache)
        {
            _settings = settings.Value;
            _cache = cache;

            var productInformation = new ProductHeaderValue(_settings.Username ?? "CvSite-App");

            if (!string.IsNullOrEmpty(_settings.Token))
            {
                _githubClient = new GitHubClient(productInformation)
                {
                    // ודא ש-Token הוא מסוג string
                    Credentials = new Credentials(Convert.ToString(_settings.Token)) 
                };
            }
            else
            {
                _githubClient = new GitHubClient(productInformation);
            }
        }

        // מימוש הפעולה: שליפת פורטפוליו מלא עם Caching
        public async Task<IEnumerable<RepoDto>> GetRepositoriesAsync(string username)
        {
            if (_cache.TryGetValue(CacheKey, out IEnumerable<RepoDto>? cachedRepos))
            {
                return cachedRepos!;
            }

            var repos = await _githubClient.Repository.GetAllForUser(username);
            var repoDtos = new List<RepoDto>();

            foreach (var repo in repos)
            {
                if (repo.Fork || string.IsNullOrEmpty(repo.Name) || repo.Owner == null || string.IsNullOrEmpty(repo.Owner.Login))
                {
                    continue;
                }

                // שליפת ספירת Pull Requests פתוחים (דורש קריאה נפרדת)
                var pullRequests = await _githubClient.PullRequest.GetAllForRepository(
                    repo.Owner.Login,
                    repo.Name,
                    new PullRequestRequest { State = ItemStateFilter.Open });

                // מיפוי הנתונים
                repoDtos.Add(new RepoDto
                {
                    Name = repo.Name,
                    Url = repo.HtmlUrl,
                    Description = repo.Description,
                    Language = repo.Language,
                    StargazersCount = repo.StargazersCount,
                    PullRequestsCount = pullRequests.Count,
                    LastCommitDate = repo.PushedAt.HasValue ? repo.PushedAt.Value.DateTime : DateTime.MinValue
                });
            }

            var finalRepos = repoDtos.OrderByDescending(r => r.LastCommitDate).ToList();

            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(30));

            _cache.Set(CacheKey, finalRepos, cacheEntryOptions);

            return finalRepos;
        }

        // מימוש הפעולה: חיפוש רפוזיטורים ציבוריים (עם התיקונים לשפה ול-Query)
        public async Task<IEnumerable<RepoDto>> SearchRepositoriesAsync(
            string? repoName, string? language, string? username)
        {
            // בניית מחרוזת שאילתה (Query) לחיפוש
            var qParts = new List<string>();

            if (!string.IsNullOrEmpty(repoName))
            {
                qParts.Add(repoName);
            }

            if (!string.IsNullOrEmpty(username))
            {
                // GitHub Search Syntax: user:username
                qParts.Add($"user:{username}");
            }

            if (!string.IsNullOrEmpty(language))
            {
                // התיקון לחיפוש C#: שימוש במרכאות עוטפות מאפשר סימנים מיוחדים
                qParts.Add($"language:\"{language}\"");
            }

            // אם אין קריטריונים לחיפוש, נחזיר רשימה ריקה
            if (!qParts.Any())
            {
                return new List<RepoDto>();
            }

            // יצירת מחרוזת השאילתה המלאה
            string finalQuery = string.Join(" ", qParts);

            // יצירת ה-request באמצעות הקונסטרוקטור שמקבל את מחרוזת ה-Query
            var request = new SearchRepositoriesRequest(finalQuery) 
            {
                SortField = RepoSearchSort.Stars,
                Order = SortDirection.Descending,
                PerPage = 100
            };

            var result = await _githubClient.Search.SearchRepo(request);

            // מיפוי הנתונים והוספת ספירת Pull Requests
            var tasks = result.Items.Select(async repo =>
            {
                var ownerLogin = repo.Owner?.Login ?? string.Empty;
                var prCount = string.IsNullOrEmpty(ownerLogin)
                    ? 0
                    : await GetPullRequestCountAsync(ownerLogin, repo.Name);
                    
                return MapToRepoDto(repo, prCount); 
            });

            return await Task.WhenAll(tasks);
        }

        // עזר למיפוי Repository ל-RepoDto 
        private RepoDto MapToRepoDto(Repository repo, int pullRequestsCount)
        {
            return new RepoDto
            {
                Name = repo.Name,
                Url = repo.HtmlUrl,
                Description = repo.Description,
                Language = repo.Language,
                StargazersCount = repo.StargazersCount, 
                PullRequestsCount = pullRequestsCount,
                LastCommitDate = repo.UpdatedAt.DateTime 
            };
        }

        // עזר לשליפת ספירת Pull Requests עבור רפוזיטורי נתון
        private async Task<int> GetPullRequestCountAsync(string owner, string repoName)
        {
            var pullRequests = await _githubClient.PullRequest.GetAllForRepository(
                owner,
                repoName,
                new PullRequestRequest { State = ItemStateFilter.Open });

            return pullRequests.Count;
        }
    } // סוגר המחלקה GitHubService

} // סוגר ה-namespace CvSite.Service