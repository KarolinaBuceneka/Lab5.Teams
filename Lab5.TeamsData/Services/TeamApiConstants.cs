namespace Lab5.TeamsData.Services
{
    public static class TeamApiConstants
    {
        public static readonly string BaseAddress =
            DeviceInfo.Platform == DevicePlatform.Android
                ? "http://10.0.2.2:5133"
                : "http://localhost:5133";

        public const string TeamsUrl = "api/teams";
        public const string PlayersUrl = "players";
    }
}