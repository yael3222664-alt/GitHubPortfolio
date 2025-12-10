// GitHubPortfolio.Service/GitHubOptions.cs
namespace GitHubPortfolio.Service
{
    public class GitHubOptions
    {
        public const string GitHubOptionsSection = "GitHubOptions";
        // שימוש ב-! כדי להשתיק את האזהרה, מאחר ש-ASP.NET Configuration יספק את הערך.
        public string Username { get; set; } = null!; 
        public string Token { get; set; } = null!;
    }
}