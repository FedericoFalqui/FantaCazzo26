namespace FantaCazzo26.Models;

public class DashboardViewModel
{
    public List<Squad> Squads { get; set; } = new();

    public List<Acquisition> LatestTransfers { get; set; } = new();

    public int TotalPlayers { get; set; }

    public int TotalTeams { get; set; }
}