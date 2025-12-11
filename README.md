# GitHub Portfolio API - Setup Guide

## 🎯 Project Overview
A .NET Core Web API that integrates with GitHub to display a developer's portfolio and search public repositories.

## 📁 Project Structure
```
GitHubPortfolio/
├── GitHubPortfolio.Api/          (Web API - Controllers & Server)
├── GitHubPortfolio.Service/      (Business Logic - GitHub Integration)
└── GitHubPortfolio.sln           (Solution File)
```

## ✅ Setup Instructions

### 1. Prerequisites
- .NET 10.0 SDK installed
- GitHub Personal Access Token (PAT)
  - [Create GitHub Token](https://github.com/settings/tokens)
  - Scope: `repo`, `user`

### 2. Configure GitHub Credentials

#### Option A: Using User Secrets (Recommended for Development)
```powershell
cd GitHubPortfolio.Api

# Set username
dotnet user-secrets set "GitHubOptions:Username" "your_github_username"

# Set token
dotnet user-secrets set "GitHubOptions:Token" "your_github_token"

# Verify secrets are set
dotnet user-secrets list
```

#### Option B: Using appsettings.json (For Testing)
Edit `appsettings.Development.json`:
```json
{
  "GitHubOptions": {
    "Username": "your_github_username",
    "Token": "your_github_token"
  }
}
```

⚠️ **Never commit tokens to version control!**

### 3. Build & Run

```powershell
# Restore dependencies
dotnet restore

# Build solution
dotnet build

# Run the API
dotnet run --project GitHubPortfolio.Api

# API will be available at: https://localhost:5001 (or port shown in console)
```

## 🚀 API Endpoints

### 1. Get Portfolio
**Endpoint:** `GET /api/portfolio/portfolio`

Returns all repositories for the authenticated user with detailed information.

**Response:**
```json
[
  {
    "name": "repo-name",
    "htmlUrl": "https://github.com/username/repo-name",
    "stars": 42,
    "languages": ["C#", "JavaScript"],
    "lastCommit": "2025-12-10T10:30:00Z",
    "totalPullRequests": 5,
    "websiteUrl": "https://example.com"
  }
]
```

### 2. Search Repositories
**Endpoint:** `GET /api/portfolio/search`

Search public GitHub repositories with optional filters.

**Query Parameters:**
- `repoName` (optional): Repository name
- `language` (optional): Programming language
- `username` (optional): Repository owner

**Example:**
```
GET /api/portfolio/search?repoName=vue&language=javascript&username=vuejs
```

**Response:** Returns matching public repositories from GitHub

### 3. Clear Cache
**Endpoint:** `POST /api/portfolio/cache/clear`

Forces a fresh fetch from GitHub by clearing the cached portfolio.

**Response:**
```json
{
  "message": "Cache cleared successfully"
}
```

## 🔄 Caching
- Portfolio data is cached for **30 minutes** by default
- Search results are **not cached** (real-time queries)
- Use the `/cache/clear` endpoint to refresh immediately

## 📊 Technology Stack
- **Framework:** .NET 10.0
- **API Style:** RESTful
- **GitHub Integration:** Octokit NuGet Package
- **Caching:** In-Memory Cache with Decorator Pattern
- **Documentation:** Swagger/OpenAPI
- **Dependency Injection:** Scrutor (Decorator Registration)

## 🛠️ Key Classes

### `GitHubService`
- Core implementation for GitHub API integration
- Methods:
  - `GetPortfolioAsync()` - Fetch user's repositories
  - `SearchRepositoriesAsync()` - Search public repos

### `GitHubServiceCachingDecorator`
- Adds caching layer on top of GitHubService
- Implements decorator pattern for clean separation of concerns

### `PortfolioController`
- Exposes API endpoints
- Handles HTTP requests/responses
- Includes error handling and logging

## 📝 Troubleshooting

### Issue: "Invalid credentials"
- ✅ Verify GitHub token is correct
- ✅ Check token has required scopes
- ✅ Ensure secrets are set properly: `dotnet user-secrets list`

### Issue: "API not responding"
- ✅ Ensure API is running: `dotnet run`
- ✅ Check port (default: 5001)
- ✅ Verify Swagger UI at `https://localhost:5001`

### Issue: "Empty portfolio results"
- ✅ User might have no public repositories
- ✅ Check GitHub API rate limits (60 requests/hour without auth)

## 📚 References
- [Octokit Documentation](https://octokitnet.readthedocs.io/)
- [Microsoft Learn - ASP.NET Core](https://learn.microsoft.com/aspnet/core/)
- [GitHub API Docs](https://docs.github.com/rest)

## 🔐 Security Notes
- Never hardcode credentials
- Always use User Secrets for development
- Use environment variables in production
- Keep GitHub tokens private and rotate regularly

---
**Happy Coding! 🚀**
