using Lab5.TeamsData.Models;

namespace Lab5.TeamsData.Interfaces
{
    public interface ITeamDataRepository
    {
        Task<Team[]> GetListAsync();
        Task<Team[]> SearchAsync(string? country, string? sport, string? coach);
        Task<Player[]> GetPlayersAsync(int teamId);
        Task UpdateTeamAsync(Team team);
    }
}