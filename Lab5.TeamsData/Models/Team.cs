namespace Lab5.TeamsData.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string Country { get; set; } = string.Empty;
        public string Sport { get; set; } = string.Empty;
        public string Coach { get; set; } = string.Empty;
    }
}