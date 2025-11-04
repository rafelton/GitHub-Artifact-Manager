# GitHub Artifact Manager

A C# console application to list and delete GitHub Action artifacts from your repositories.

## Features

- List all artifacts in a repository with details (ID, name, size, creation date)
- Delete specific artifacts by ID
- Delete all artifacts at once
- Interactive console menu
- Direct GitHub REST API integration

## Prerequisites

- .NET 10.0 or higher
- GitHub Personal Access Token with appropriate permissions

## Creating a GitHub Personal Access Token

1. Go to GitHub Settings > Developer settings > Personal access tokens > Tokens (classic)
2. Click "Generate new token (classic)"
3. Give your token a descriptive name
4. Select the following scopes:
   - `repo` (Full control of private repositories)
   - Or at minimum: `actions:read` and `actions:write`
5. Click "Generate token"
6. Copy the token immediately (you won't be able to see it again)

## Installation

1. Clone or download this project
2. Navigate to the project directory
3. Restore dependencies:
   ```bash
   dotnet restore
   ```

## Usage

1. Run the application:
   ```bash
   dotnet run
   ```

2. When prompted, enter:
   - Your GitHub Personal Access Token
   - Repository owner (username or organization)
   - Repository name

3. Use the interactive menu:
   - **Option 1**: List all artifacts - Shows all artifacts with their details
   - **Option 2**: Delete specific artifact - Delete a single artifact by ID
   - **Option 3**: Delete all artifacts - Delete all artifacts (with confirmation)
   - **Option 4**: Exit - Close the application

## Example

```
=== GitHub Artifact Manager ===

Enter your GitHub Personal Access Token: ghp_xxxxxxxxxxxxxxxxxxxx
Enter repository owner (username or organization): myusername
Enter repository name: myrepo

=== Menu ===
1. List all artifacts
2. Delete specific artifact
3. Delete all artifacts
4. Exit

Select an option: 1

Fetching artifacts...

Found 3 artifact(s):

ID         Name                                     Size (MB)       Created
------------------------------------------------------------------------------------------
123456789  build-artifacts                          2.45            2025-11-01T10:30:00Z
123456790  test-results                             0.12            2025-11-02T14:22:00Z
123456791  deployment-package                       15.67           2025-11-03T09:15:00Z
```

## Security Notes

- Never commit your Personal Access Token to version control
- Keep your token secure and don't share it
- Use tokens with minimal required permissions
- Rotate your tokens regularly

## API Rate Limits

GitHub API has rate limits:
- Authenticated requests: 5,000 requests per hour
- This application is well within these limits for normal usage

## Troubleshooting

**401 Unauthorized**: Check that your Personal Access Token is valid and has the correct permissions

**404 Not Found**: Verify the repository owner and name are correct

**403 Forbidden**: Your token may not have sufficient permissions for the repository

## Dependencies

- [Octokit](https://github.com/octokit/octokit.net) - GitHub API client library
- System.Net.Http - HTTP client for direct API calls
- System.Text.Json - JSON parsing

## License

This project is provided as-is for educational and personal use.
