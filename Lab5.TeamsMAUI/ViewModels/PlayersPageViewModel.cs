using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Lab5.TeamsData.Interfaces;
using Lab5.TeamsData.Models;
using Lab5.TeamsMAUI.Messages;
using System.Collections.ObjectModel;

namespace Lab5.TeamsMAUI.ViewModels
{
    public class PlayersPageViewModel : ViewModelBase
    {
        private readonly ITeamDataRepository _repository;
        private readonly IPlayerDataRepository _playerRepository;

        public PlayersPageViewModel(ITeamDataRepository repository, IPlayerDataRepository playerRepository)
        {
            _repository = repository;
            _playerRepository = playerRepository;
            LoadPlayersCommand = new AsyncRelayCommand(LoadPlayersAsync);
            EditTeamCommand = new RelayCommand(StartEditTeam, () => Team != null);
            SaveTeamCommand = new AsyncRelayCommand(SaveTeamAsync, CanSaveTeam);
            CancelTeamCommand = new RelayCommand(CancelEditTeam);
            SavePlayerCommand = new AsyncRelayCommand(SavePlayerAsync, CanSavePlayer);
            CancelPlayerCommand = new RelayCommand(() => SelectedPlayer = null);
            DeletePlayerCommand = new RelayCommand(() => IsDeleteConfirmationVisible = true,
                () => SelectedPlayer != null);
            ConfirmDeletePlayerCommand = new AsyncRelayCommand(DeletePlayerAsync);
            CancelDeletePlayerCommand = new RelayCommand(() => IsDeleteConfirmationVisible = false);
        }

        public IAsyncRelayCommand LoadPlayersCommand { get; }
        public IRelayCommand EditTeamCommand { get; }
        public IAsyncRelayCommand SaveTeamCommand { get; }
        public IRelayCommand CancelTeamCommand { get; }
        public IAsyncRelayCommand SavePlayerCommand { get; }
        public IRelayCommand CancelPlayerCommand { get; }
        public IRelayCommand DeletePlayerCommand { get; }
        public IAsyncRelayCommand ConfirmDeletePlayerCommand { get; }
        public IRelayCommand CancelDeletePlayerCommand { get; }

        public ObservableCollection<Player> Players { get; } = new();

        private Team? _team;
        public Team? Team
        {
            get => _team;
            set
            {
                if (SetProperty(ref _team, value))
                {
                    IsEditingTeam = false;
                    SelectedPlayer = null;
                    EditTeamCommand.NotifyCanExecuteChanged();
                    LoadPlayersCommand.Execute(null);
                }
            }
        }
        private bool _isEditingTeam;
        public bool IsEditingTeam
        {
            get => _isEditingTeam;
            set
            {
                if (SetProperty(ref _isEditingTeam, value))
                {
                    OnPropertyChanged(nameof(IsViewingTeam));
                }
            }
        }

        public bool IsViewingTeam => !IsEditingTeam;
        private Player? _selectedPlayer;
        public Player? SelectedPlayer
        {
            get => _selectedPlayer;
            set
            {
                if (SetProperty(ref _selectedPlayer, value))
                {
                    EditPlayerName = value?.Name;
                    EditPlayerSurname = value?.Surname;
                    EditPlayerAge = value?.Age.ToString();
                    IsDeleteConfirmationVisible = false;

                    OnPropertyChanged(nameof(IsPlayerSelected));
                    SavePlayerCommand.NotifyCanExecuteChanged();
                    DeletePlayerCommand.NotifyCanExecuteChanged();
                }
            }
        }

        public bool IsPlayerSelected => SelectedPlayer != null;
        private string? _playerNameError;
        public string? PlayerNameError
        {
            get => _playerNameError;
            set
            {
                if (SetProperty(ref _playerNameError, value))
                {
                    OnPropertyChanged(nameof(HasPlayerNameError));
                }
            }
        }

        public bool HasPlayerNameError => PlayerNameError != null;

        private string? _playerSurnameError;
        public string? PlayerSurnameError
        {
            get => _playerSurnameError;
            set
            {
                if (SetProperty(ref _playerSurnameError, value))
                {
                    OnPropertyChanged(nameof(HasPlayerSurnameError));
                }
            }
        }

        public bool HasPlayerSurnameError => PlayerSurnameError != null;

        private string? _playerAgeError;
        public string? PlayerAgeError
        {
            get => _playerAgeError;
            set
            {
                if (SetProperty(ref _playerAgeError, value))
                {
                    OnPropertyChanged(nameof(HasPlayerAgeError));
                }
            }
        }

        public bool HasPlayerAgeError => PlayerAgeError != null;
        private const int PlayerNameMaxLength = 50;
        private const int PlayerSurnameMaxLength = 50;

        private string? _editPlayerName;
        public string? EditPlayerName
        {
            get => _editPlayerName;
            set
            {
                if (SetProperty(ref _editPlayerName, value))
                {
                    PlayerNameError = ValidateRequired(value, PlayerNameMaxLength);
                    SavePlayerCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private string? _editPlayerSurname;
        public string? EditPlayerSurname
        {
            get => _editPlayerSurname;
            set
            {
                if (SetProperty(ref _editPlayerSurname, value))
                {
                    PlayerSurnameError = ValidateRequired(value, PlayerSurnameMaxLength);
                    SavePlayerCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private string? _editPlayerAge;
        public string? EditPlayerAge
        {
            get => _editPlayerAge;
            set
            {
                if (SetProperty(ref _editPlayerAge, value))
                {
                    PlayerAgeError = string.IsNullOrWhiteSpace(value)
                        ? "Lauks ir obligāts."
                        : int.TryParse(value, out _)
                            ? null
                            : "Ievadiet veselu skaitli.";

                    SavePlayerCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private bool _isDeleteConfirmationVisible;
        public bool IsDeleteConfirmationVisible
        {
            get => _isDeleteConfirmationVisible;
            set => SetProperty(ref _isDeleteConfirmationVisible, value);
        }
        private string? _countryError;
        public string? CountryError
        {
            get => _countryError;
            set
            {
                if (SetProperty(ref _countryError, value))
                {
                    OnPropertyChanged(nameof(HasCountryError));
                }
            }
        }

        public bool HasCountryError => CountryError != null;

        private string? _sportError;
        public string? SportError
        {
            get => _sportError;
            set
            {
                if (SetProperty(ref _sportError, value))
                {
                    OnPropertyChanged(nameof(HasSportError));
                }
            }
        }

        public bool HasSportError => SportError != null;

        private string? _coachError;
        public string? CoachError
        {
            get => _coachError;
            set
            {
                if (SetProperty(ref _coachError, value))
                {
                    OnPropertyChanged(nameof(HasCoachError));
                }
            }
        }

        public bool HasCoachError => CoachError != null;

        private string? _editCountry;
        public string? EditCountry
        {
            get => _editCountry;
            set
            {
                if (SetProperty(ref _editCountry, value))
                {
                    CountryError = ValidateRequired(value, CountryMaxLength);
                    SaveTeamCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private string? _editSport;
        public string? EditSport
        {
            get => _editSport;
            set
            {
                if (SetProperty(ref _editSport, value))
                {
                    SportError = ValidateRequired(value, SportMaxLength);
                    SaveTeamCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private string? _editCoach;
        public string? EditCoach
        {
            get => _editCoach;
            set
            {
                if (SetProperty(ref _editCoach, value))
                {
                    CoachError = ValidateRequired(value, CoachMaxLength);
                    SaveTeamCommand.NotifyCanExecuteChanged();
                }
            }
        }
        private const int CountryMaxLength = 50;
        private const int SportMaxLength = 50;
        private const int CoachMaxLength = 50;

        private static string? ValidateRequired(string? value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "Lauks ir obligāts.";
            }

            if (value.Trim().Length > maxLength)
            {
                return $"Ne vairāk kā {maxLength} simboli.";
            }

            return null;
        }
        private void StartEditTeam()
        {
            if (Team == null)
            {
                return;
            }

            EditCountry = Team.Country;
            EditSport = Team.Sport;
            EditCoach = Team.Coach;
            ErrorMessage = null;
            IsEditingTeam = true;
        }

        private void CancelEditTeam()
        {
            IsEditingTeam = false;
            ErrorMessage = null;
        }

        private bool CanSaveTeam()
        {
            return Team != null
                && CountryError == null
                && SportError == null
                && CoachError == null;
        }
        private async Task SaveTeamAsync()
        {
            if (Team == null)
            {
                return;
            }

            var updated = new Team
            {
                Id = Team.Id,
                Country = EditCountry!.Trim(),
                Sport = EditSport!.Trim(),
                Coach = EditCoach!.Trim()
            };

            IsBusy = true;
            ErrorMessage = null;

            try
            {
                await _repository.UpdateTeamAsync(updated);

                // Paziņojam komandu sarakstam, ka ieraksts ir mainīts (1.6. solis)
                WeakReferenceMessenger.Default.Send(new TeamUpdatedMessage(updated));

                IsEditingTeam = false;
                Team = updated;
            }
            catch (Exception ex)
            {
                ErrorMessage = DescribeError(ex);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadPlayersAsync()
        {
            Players.Clear();
            if (Team == null)
            {
                return;
            }

            IsBusy = true;
            ErrorMessage = null;

            try
            {
                foreach (var player in await _repository.GetPlayersAsync(Team.Id))
                {
                    Players.Add(player);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = DescribeError(ex);
            }
            finally
            {
                IsBusy = false;
            }
        }
        private bool CanSavePlayer()
        {
            return Team != null
                && SelectedPlayer != null
                && PlayerNameError == null
                && PlayerSurnameError == null
                && PlayerAgeError == null;
        }

        private async Task SavePlayerAsync()
        {
            if (Team == null || SelectedPlayer == null || !CanSavePlayer())
            {
                return;
            }

            var player = new Player
            {
                Id = SelectedPlayer.Id,
                Name = EditPlayerName!.Trim(),
                Surname = EditPlayerSurname!.Trim(),
                Age = int.Parse(EditPlayerAge!)
            };

            await RunPlayerChangeAsync(() =>
                _playerRepository.UpdatePlayerAsync(Team.Id, player));
        }

        private async Task DeletePlayerAsync()
        {
            if (Team == null || SelectedPlayer == null)
            {
                return;
            }

            await RunPlayerChangeAsync(() =>
                _playerRepository.DeletePlayerAsync(Team.Id, SelectedPlayer.Id));
        }

        private async Task RunPlayerChangeAsync(Func<Task> change)
        {
            IsBusy = true;
            ErrorMessage = null;

            try
            {
                await change();
                SelectedPlayer = null;
                await LoadPlayersAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = DescribeError(ex);
            }
            finally
            {
                IsBusy = false;
                IsDeleteConfirmationVisible = false;
            }
        }
    }
}