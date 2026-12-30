using Lab5.TeamsData.Interfaces;
using Lab5.TeamsData.Models;

namespace Lab5.TeamsData.Services
{
    public class PlayerDataRepository : IPlayerDataRepository
    {
        private readonly ITeamApiClient _apiClient;

        public PlayerDataRepository(ITeamApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task UpdatePlayerAsync(int teamId, Player player)
        {
            return _apiClient.UpdateItemAsync(PlayerUrl(teamId, player.Id), player);
        }

        public Task DeletePlayerAsync(int teamId, int playerId)
        {
            return _apiClient.DeleteItemAsync(PlayerUrl(teamId, playerId));
        }

        private static string PlayerUrl(int teamId, int playerId) =>
            $"{TeamApiConstants.TeamsUrl}/{teamId}/{TeamApiConstants.PlayersUrl}/{playerId}";
    }
}