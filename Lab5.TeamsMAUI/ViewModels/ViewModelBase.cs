using CommunityToolkit.Mvvm.ComponentModel;
using System.Net;

namespace Lab5.TeamsMAUI.ViewModels
{
    public class ViewModelBase : ObservableObject
    {
        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string? _errorMessage;
        public string? ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        // Pārvērš izņēmumu lietotājam saprotamā paziņojumā
        protected static string DescribeError(Exception ex)
        {
            return ex switch
            {
                HttpRequestException { StatusCode: HttpStatusCode.BadRequest } =>
                    "Serveris noraidīja datus (400). Pārbaudiet ievadītās vērtības.",

                HttpRequestException { StatusCode: HttpStatusCode.NotFound } =>
                    "Ieraksts nav atrasts (404). Iespējams, tas jau ir izdzēsts.",

                HttpRequestException { StatusCode: null } =>
                    "Nav savienojuma ar API. Pārbaudiet, vai Web API ir palaists.",

                TaskCanceledException =>
                    "API neatbild (beidzās gaidīšanas laiks).",

                _ => $"Kļūda: {ex.Message}"
            };
        }
    }
}