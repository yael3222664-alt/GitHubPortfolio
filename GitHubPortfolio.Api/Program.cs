// GitHubPortfolio.Api/Program.cs
using GitHubPortfolio.Service;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Caching.Memory;
using Scrutor;

var builder = WebApplication.CreateBuilder(args);

// הוספת שירותי Controller
builder.Services.AddControllers();

// --- הגדרות שירותים (Dependency Injection) ---

// 1. הגדרת Caching בזיכרון (IMemoryCache)
builder.Services.AddMemoryCache();

// 2. הגדרת ה-Options Pattern: טעינת ה-GitHubOptions מהתצורה
// (ה-Configuration יכלול את secrets.json בו שמורים Username ו-Token)
builder.Services.Configure<GitHubOptions>(
    builder.Configuration.GetSection(GitHubOptions.GitHubOptionsSection));

// 3. רישום ה-Service וה-Caching Decorator באמצעות Scrutor:
// תחילה - רישום ה-Service הבסיסי כ-IGitHubService
builder.Services.AddScoped<IGitHubService, GitHubService>();

// שנית - עטיפת ה-Service עם הDecorator
// כל קריאה ל-IGitHubService תעבור קודם דרך ה-Decorator ויחזור ל-GitHubService
builder.Services.Decorate<IGitHubService, GitHubServiceCachingDecorator>();

// --- בניית האפליקציה וצינור הבקשות (Middleware) ---
var app = builder.Build();

// הגדרת צינור הבקשות (Pipeline)
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();