namespace CvSite.Service
{
    // שם קבוע שבו נשתמש כדי למצוא את ההגדרות ב-secrets.json
    public static class GitHubOptions
    {
        public const string GitHub = "GitHub";
    }

    // המחלקה שתחזיק את ההגדרות שנטען מהקונפיגורציה
    public class GitHubSettings
    {
        public string? Username { get; set; }
        public string? Token { get; set; }
    }
}