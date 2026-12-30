using System.Text.Json;
using System.Net.Http.Json;
using Lab5.TeamsData.Interfaces;

namespace Lab5.TeamsData.Services
{
    public class TeamApiClient : ITeamApiClient
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient _httpClient = new()
        {
            BaseAddress = new Uri(TeamApiConstants.BaseAddress),
            Timeout = TimeSpan.FromSeconds(15)
        };

        public async Task<T[]> GetItemsAsync<T>(string url) where T : class
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T[]>(json, JsonOptions) ?? Array.Empty<T>();
        }
        public async Task UpdateItemAsync<T>(string url, T item) where T : class
        {
            var response = await _httpClient.PutAsJsonAsync(url, item);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteItemAsync(string url)
        {
            var response = await _httpClient.DeleteAsync(url);
            response.EnsureSuccessStatusCode();
        }
    }
}