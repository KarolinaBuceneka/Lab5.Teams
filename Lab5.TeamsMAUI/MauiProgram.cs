using Lab5.TeamsData.Interfaces;
using Lab5.TeamsData.Services;
using Lab5.TeamsMAUI.ViewModels;
using Microsoft.Extensions.Logging;

namespace Lab5.TeamsMAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Datu slānis
            builder.Services.AddSingleton<ITeamApiClient, TeamApiClient>();
            builder.Services.AddSingleton<ITeamDataRepository, TeamDataRepository>();
            builder.Services.AddSingleton<IPlayerDataRepository, PlayerDataRepository>();

            // ViewModel klases un lapas
            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<PlayersPageViewModel>();
            builder.Services.AddSingleton<PlayersPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}