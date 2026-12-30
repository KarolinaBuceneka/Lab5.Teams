using Lab5.TeamsData.Interfaces;
using Lab5.TeamsData.Models;

namespace Lab5.TeamsData.Services
{
    public class TeamDataRepository : ITeamDataRepository
    {
        private readonly ITeamApiClient _apiClient;

        public TeamDataRepository(ITeamApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<Team[]> GetListAsync()
        {
            return _apiClient.GetItemsAsync<Team>(TeamApiConstants.TeamsUrl);
        }

        public Task<Team[]> SearchAsync(string? country, string? sport, string? coach)
        {
            var url = $"{TeamApiConstants.TeamsUrl}/search" +
                $"?country={Uri.EscapeDataString(country ?? string.Empty)}" +
                $"&sport={Uri.EscapeDataString(sport ?? string.Empty)}" +
                $"&coach={Uri.EscapeDataString(coach ?? string.Empty)}";

            return _apiClient.GetItemsAsync<Team>(url);
        }

        public Task<Player[]> GetPlayersAsync(int teamId)
        {
            return _apiClient.GetItemsAsync<Player>(
                $"{TeamApiConstants.TeamsUrl}/{teamId}/{TeamApiConstants.PlayersUrl}");
        }
        public Task UpdateTeamAsync(Team team)
        {
            return _apiClient.UpdateItemAsync($"{TeamApiConstants.TeamsUrl}/{team.Id}", team);
        }
    }
}