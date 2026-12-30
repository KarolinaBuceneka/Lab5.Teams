using Lab5.TeamsData.Models;
using Lab5.TeamsMAUI.ViewModels;

namespace Lab5.TeamsMAUI;

[QueryProperty(nameof(Team), "Team")]
public partial class PlayersPage : ContentPage
{
    private readonly PlayersPageViewModel _viewModel;

    public PlayersPage(PlayersPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    public Team? Team
    {
        get => _viewModel.Team;
        set => _viewModel.Team = value;
    }
}