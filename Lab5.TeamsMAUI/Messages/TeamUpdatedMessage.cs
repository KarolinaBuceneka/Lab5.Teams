using CommunityToolkit.Mvvm.Messaging.Messages;
using Lab5.TeamsData.Models;

namespace Lab5.TeamsMAUI.Messages
{
    public class TeamUpdatedMessage : ValueChangedMessage<Team>
    {
        public TeamUpdatedMessage(Team team) : base(team)
        {
        }
    }
}