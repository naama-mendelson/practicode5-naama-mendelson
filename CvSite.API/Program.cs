using CvSite.Service; // מאפשר גישה לממשק IGitHubService
using CvSite.Service.Models;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// הגדרת שם מדיניות CORS קבוע
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins"; 

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddMemoryCache(); // הוספת Caching
builder.Services.AddScoped<IGitHubService, GitHubService>();
builder.Services.Configure<GitHubSettings>(
    builder.Configuration.GetSection(GitHubOptions.GitHub));

// הוספת שירותי CORS עם המדיניות שלנו
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      builder =>
                      {
                          // הקליינט שלנו רץ על פורט 5173
                          builder.WithOrigins("http://localhost:5173") 
                                 .AllowAnyHeader()
                                 .AllowAnyMethod();
                      });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// הפעלת CORS middleware
app.UseCors(MyAllowSpecificOrigins); // <<<<<<<< שורה קריטית שהוספנו!

// הוספת נקודת קצה חדשה: /api/cv/repos
app.MapGet("/api/cv/repos/{username}", async (IGitHubService service, string username) =>
{
    // בדיקה בסיסית לשם משתמש
    if (string.IsNullOrEmpty(username))
    {
        return Results.BadRequest("חסר שם משתמש (username)");
    }

    try
    {
        // קריאה לשירות GitHub שהוזרק אוטומטית (DI)
        var repos = await service.GetRepositoriesAsync(username);

        if (!repos.Any())
        {
            return Results.NotFound($"לא נמצאו פרויקטים עבור המשתמש {username} (או שאין לו פרויקטים ציבוריים).");
        }

        return Results.Ok(repos);
    }
    catch (Exception) // הוסר השימוש ב-ex כדי למנוע אזהרת קומפילציה
    {
        // במקרה של שגיאה (כמו משתמש לא קיים), נחזיר הודעת שגיאה
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("GetGitHubRepositories")
.WithOpenApi();

// הוספת נקודת קצה לחיפוש: /api/cv/search
app.MapGet("/api/cv/search", async (
    IGitHubService service, 
    string? repoName, 
    string? language, 
    string? username) =>
{
    try
    {
        // קריאה לשירות החיפוש
        var repos = await service.SearchRepositoriesAsync(repoName, language, username);

        if (!repos.Any())
        {
            return Results.NotFound("לא נמצאו פרויקטים העונים לקריטריוני החיפוש.");
        }

        return Results.Ok(repos);
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("SearchGitHubRepositories")
.WithOpenApi();

app.Run();