using Octokit;
using System.Net.Http.Headers;

namespace GitHubArtifactManager
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== GitHub Artifact Manager ===\n");

            // Get GitHub credentials
            Console.Write("Enter your GitHub Personal Access Token: ");
            string? token = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(token))
            {
                Console.WriteLine("Error: Token is required!");
                return;
            }

            Console.Write("Enter repository owner (username or organization): ");
            string? owner = Console.ReadLine();

            Console.Write("Enter repository name: ");
            string? repoName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(repoName))
            {
                Console.WriteLine("Error: Owner and repository name are required!");
                return;
            }

            var artifactManager = new GitHubArtifactManager(token, owner, repoName);

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Menu ===");
                Console.WriteLine("1. List all artifacts");
                Console.WriteLine("2. Delete specific artifact");
                Console.WriteLine("3. Delete all artifacts");
                Console.WriteLine("4. Exit");
                Console.Write("\nSelect an option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await artifactManager.ListArtifactsAsync();
                        break;
                    case "2":
                        await artifactManager.DeleteSpecificArtifactAsync();
                        break;
                    case "3":
                        await artifactManager.DeleteAllArtifactsAsync();
                        break;
                    case "4":
                        exit = true;
                        Console.WriteLine("Exiting...");
                        break;
                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }
            }
        }
    }

    public class GitHubArtifactManager
    {
        private readonly string _token;
        private readonly string _owner;
        private readonly string _repoName;
        private readonly HttpClient _httpClient;

        public GitHubArtifactManager(string token, string owner, string repoName)
        {
            _token = token;
            _owner = owner;
            _repoName = repoName;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("GitHubArtifactManager", "1.0"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            _httpClient.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
        }

        public async Task ListArtifactsAsync()
        {
            try
            {
                Console.WriteLine("\nFetching artifacts...\n");

                var url = $"https://api.github.com/repos/{_owner}/{_repoName}/actions/artifacts";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                    return;
                }

                var content = await response.Content.ReadAsStringAsync();
                var artifactsResponse = System.Text.Json.JsonDocument.Parse(content);
                var artifacts = artifactsResponse.RootElement.GetProperty("artifacts");

                if (artifacts.GetArrayLength() == 0)
                {
                    Console.WriteLine("No artifacts found!");
                    return;
                }

                Console.WriteLine($"Found {artifacts.GetArrayLength()} artifact(s):\n");
                Console.WriteLine("{0,-10} {1,-40} {2,-15} {3,-20}", "ID", "Name", "Size (MB)", "Created");
                Console.WriteLine(new string('-', 90));

                foreach (var artifact in artifacts.EnumerateArray())
                {
                    var id = artifact.GetProperty("id").GetInt64();
                    var name = artifact.GetProperty("name").GetString() ?? "N/A";
                    var sizeInBytes = artifact.GetProperty("size_in_bytes").GetInt64();
                    var sizeInMB = sizeInBytes / (1024.0 * 1024.0);
                    var createdAt = artifact.GetProperty("created_at").GetString() ?? "N/A";

                    Console.WriteLine("{0,-10} {1,-40} {2,-15:F2} {3,-20}", id, name, sizeInMB, createdAt);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error listing artifacts: {ex.Message}");
            }
        }

        public async Task DeleteSpecificArtifactAsync()
        {
            Console.Write("\nEnter artifact ID to delete: ");
            string? input = Console.ReadLine();

            if (!long.TryParse(input, out long artifactId))
            {
                Console.WriteLine("Invalid artifact ID!");
                return;
            }

            Console.Write($"Are you sure you want to delete artifact {artifactId}? (y/n): ");
            string? confirm = Console.ReadLine();

            if (confirm?.ToLower() != "y")
            {
                Console.WriteLine("Deletion cancelled.");
                return;
            }

            await DeleteArtifactByIdAsync(artifactId);
        }

        public async Task DeleteAllArtifactsAsync()
        {
            try
            {
                Console.WriteLine("\nFetching all artifacts...");

                var url = $"https://api.github.com/repos/{_owner}/{_repoName}/actions/artifacts";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                    return;
                }

                var content = await response.Content.ReadAsStringAsync();
                var artifactsResponse = System.Text.Json.JsonDocument.Parse(content);
                var artifacts = artifactsResponse.RootElement.GetProperty("artifacts");

                if (artifacts.GetArrayLength() == 0)
                {
                    Console.WriteLine("No artifacts found!");
                    return;
                }

                Console.WriteLine($"Found {artifacts.GetArrayLength()} artifact(s).");
                Console.Write("Are you sure you want to delete ALL artifacts? (y/n): ");
                string? confirm = Console.ReadLine();

                if (confirm?.ToLower() != "y")
                {
                    Console.WriteLine("Deletion cancelled.");
                    return;
                }

                int deleted = 0;
                int failed = 0;

                foreach (var artifact in artifacts.EnumerateArray())
                {
                    var id = artifact.GetProperty("id").GetInt64();
                    var name = artifact.GetProperty("name").GetString() ?? "N/A";

                    Console.Write($"Deleting artifact '{name}' (ID: {id})... ");

                    if (await DeleteArtifactByIdAsync(id, false))
                    {
                        deleted++;
                        Console.WriteLine("OK");
                    }
                    else
                    {
                        failed++;
                        Console.WriteLine("FAILED");
                    }
                }

                Console.WriteLine($"\nSummary: {deleted} deleted, {failed} failed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting artifacts: {ex.Message}");
            }
        }

        private async Task<bool> DeleteArtifactByIdAsync(long artifactId, bool showMessages = true)
        {
            try
            {
                var url = $"https://api.github.com/repos/{_owner}/{_repoName}/actions/artifacts/{artifactId}";
                var response = await _httpClient.DeleteAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    if (showMessages)
                        Console.WriteLine($"Artifact {artifactId} deleted successfully!");
                    return true;
                }
                else
                {
                    if (showMessages)
                        Console.WriteLine($"Error deleting artifact: {response.StatusCode}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                if (showMessages)
                    Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }
    }
}
