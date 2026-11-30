# GitHub Portfolio API

An ASP.NET Core Web API that powers a developer portfolio website. It connects to the owner's GitHub account, retrieves their public repositories with useful metadata, and exposes a public repository search, all behind a smart cache that refreshes only when the owner's GitHub activity changes.

## Features

- **Portfolio endpoint**: lists the owner's public repositories with:
  - programming languages used
  - date of the latest push (used as the "last commit" date)
  - star count
  - number of pull requests (open and closed)
  - homepage URL (if one is set) and repository URL
- **Public repository search**: searches all public GitHub repositories, filtered by repository name, programming language and/or username. No user-specific authentication is needed for the search itself.
- **Activity-based caching**: the portfolio is served from memory and rebuilt only when GitHub reports new activity by the owner, instead of expiring on a fixed timer.
- **Secure token handling**: the GitHub token is never stored in source code.

## Tech Stack

- C# / .NET, ASP.NET Core Web API
- [Octokit.net](https://github.com/octokit/octokit.net), the official GitHub API client for .NET
- `IMemoryCache` for in-memory caching
- [Scrutor](https://github.com/khellang/Scrutor) for the Decorator registration
- .NET User Secrets for local development configuration

## Architecture

The solution is split into two projects with a one-way dependency:

```
GitHubPortfolio.Api  ───references───►  GitHubPortfolio.Service  ───calls───►  GitHub API
```

| Project | Type | Responsibility |
|---|---|---|
| `GitHubPortfolio.Service` | Class Library | Everything related to GitHub: the `IGitHubService` interface, its Octokit-based implementation, and the data models. |
| `GitHubPortfolio.Api` | ASP.NET Core Web API | HTTP layer: controllers, dependency injection setup, and the caching decorator. |

The API depends only on the `IGitHubService` interface, so the GitHub client library can be replaced without touching the controllers.

### Caching design

Caching is implemented as a **Decorator** (`CachedGitHubService`) that wraps the real `GitHubService`:

1. On each portfolio request, the decorator asks GitHub for the owner's most recent activity event (a single lightweight call).
2. If that event is the same one recorded when the cache was filled, the cached portfolio is returned.
3. Otherwise, the portfolio is fetched again and stored together with the new activity marker.

The activity marker is read **before** fetching the portfolio, so a change that happens mid-fetch is picked up on the next request rather than being missed. Markers are compared to each other (both come from GitHub), so local clock differences cannot cause stale data.

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (the version targeted by the projects)
- A GitHub account

### 1. Clone the repository

```bash
git clone https://github.com/<your-username>/github-portfolio-api.git
cd github-portfolio-api
```

### 2. Create a GitHub personal access token

1. On GitHub, go to **Settings → Developer settings → Personal access tokens → Tokens (classic)**.
2. Click **Generate new token (classic)**.
3. Select only the **`public_repo`** scope and set a reasonable expiration.
4. Copy the token right away. GitHub shows it only once.

### 3. Store the token with User Secrets

Never commit the token. From the API project folder:

```bash
cd GitHubPortfolio.Api
dotnet user-secrets set "GitHub:Token" "<your-token>"
```

In Visual Studio you can also right-click the API project and choose **Manage User Secrets**, then add:

```json
{
  "GitHub": {
    "Token": "<your-token>"
  }
}
```

In production, provide the token as the environment variable `GitHub__Token`.

### 4. Run

```bash
dotnet run --project GitHubPortfolio.Api
```

The console prints the local URLs the server listens on (for example `https://localhost:<port>`).

## API Reference

### `GET /api/portfolio`

Returns the owner's public repositories.

```bash
curl https://localhost:<port>/api/portfolio
```

Example response (shortened):

```json
[
  {
    "name": "my-project",
    "languages": ["C#", "HTML"],
    "lastCommitDate": "2026-11-28T14:05:12+00:00",
    "stars": 3,
    "pullRequestsCount": 5,
    "homepageUrl": "https://example.com",
    "htmlUrl": "https://github.com/<owner>/my-project"
  }
]
```

### `GET /api/search`

Searches public repositories on GitHub. At least one filter is required.

| Query parameter | Description |
|---|---|
| `name` | Text to look for in the repository name |
| `language` | Programming language, for example `Python` |
| `userName` | Restrict results to a specific GitHub user |

```bash
curl "https://localhost:<port>/api/search?name=api&language=Python"
```

Notes:

- Calling the endpoint with no filters returns `400 Bad Request`.
- A search that GitHub rejects (for example, a user that does not exist) returns an empty list.
- To search for `C#`, URL-encode the `#` character: `language=C%23`.

## Design Notes and Limitations

- **Search results are lightweight.** To stay within GitHub's rate limits, search results include the primary language only and do not include pull request counts. The portfolio endpoint returns the full details.
- **"Last commit" is approximated** by the repository's last push time.
- **GitHub events can be delayed.** Cache invalidation relies on GitHub's user events, which are not guaranteed to be real time. Activity by other users (for example, someone starring a repository) is not reflected in the owner's events.
- **Rate limits.** The GitHub API limits request rates. Using a token raises the limit, and the cache reduces the number of calls.

## Possible Improvements

- Add a safety-net expiration to the cache.
- Handle GitHub rate-limit errors with a dedicated response.
- Add unit tests for the service and the caching decorator.
- Add pagination to the search endpoint.

## Author

Leah Shtul
