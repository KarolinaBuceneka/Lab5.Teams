using Lab5.TeamsData.Models;

namespace Lab5.TeamsData.Interfaces
{
    public interface IPlayerDataRepository
    {
        Task UpdatePlayerAsync(int teamId, Player player);
        Task DeletePlayerAsync(int teamId, int playerId);
    }
}