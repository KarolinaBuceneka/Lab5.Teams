using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Lab5.TeamsData.Interfaces;
using Lab5.TeamsData.Models;
using CommunityToolkit.Mvvm.Messaging;
using Lab5.TeamsMAUI.Messages;

namespace Lab5.TeamsMAUI.ViewModels
{
    public class MainPageViewModel : ViewModelBase
    {
        private readonly ITeamDataRepository _repository;

        public MainPageViewModel(ITeamDataRepository repository)
        {
            _repository = repository;

            LoadCommand = new AsyncRelayCommand(LoadDataAsync);
            SearchCommand = new AsyncRelayCommand(SearchAsync);
            ShowDetailsCommand = new AsyncRelayCommand(ShowDetailsAsync);
            WeakReferenceMessenger.Default.Register<TeamUpdatedMessage>(
    this, (recipient, message) => ((MainPageViewModel)recipient).ReplaceTeam(message.Value));

            LoadCommand.Execute(null);
        }

        public IAsyncRelayCommand LoadCommand { get; }
        public IAsyncRelayCommand SearchCommand { get; }
        public IAsyncRelayCommand ShowDetailsCommand { get; }

        public ObservableCollection<Team> Teams { get; } = new();

        private string _title = "Ielādē...";
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private Team? _selectedTeam;
        public Team? SelectedTeam
        {
            get => _selectedTeam;
            set => SetProperty(ref _selectedTeam, value);
        }

        private string? _searchCountry;
        public string? SearchCountry
        {
            get => _searchCountry;
            set => SetProperty(ref _searchCountry, value);
        }

        private string? _searchSport;
        public string? SearchSport
        {
            get => _searchSport;
            set => SetProperty(ref _searchSport, value);
        }

        private string? _searchCoach;
        public string? SearchCoach
        {
            get => _searchCoach;
            set => SetProperty(ref _searchCoach, value);
        }
        private void ReplaceTeam(Team updated)
        {
            for (var i = 0; i < Teams.Count; i++)
            {
                if (Teams[i].Id == updated.Id)
                {
                    Teams[i] = updated;
                    return;
                }
            }
        }
        private async Task LoadDataAsync()
        {
            SearchCountry = SearchSport = SearchCoach = null;
            await RunQueryAsync(() => _repository.GetListAsync());
        }

        private async Task SearchAsync()
        {
            await RunQueryAsync(() => _repository.SearchAsync(SearchCountry, SearchSport, SearchCoach));
        }

        private async Task RunQueryAsync(Func<Task<Team[]>> query)
        {
            IsBusy = true;
            ErrorMessage = null;
            Title = "Ielādē...";

            try
            {
                var data = await query();

                Teams.Clear();
                foreach (var team in data)
                {
                    Teams.Add(team);
                }

                Title = $"Komandu skaits: {Teams.Count}";
            }
            catch (Exception ex)
            {
                Title = "Dati nav ielādēti";
                ErrorMessage = DescribeError(ex);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ShowDetailsAsync()
        {
            if (SelectedTeam == null)
            {
                return;
            }

            var parameters = new ShellNavigationQueryParameters
            {
                { "Team", SelectedTeam }
            };

            await Shell.Current.GoToAsync("//PlayersPage", parameters);

            // Notīram izvēli, lai to pašu komandu varētu izvēlēties vēlreiz
            SelectedTeam = null;
        }
    }
}