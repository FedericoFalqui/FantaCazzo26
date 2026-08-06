namespace FantaCazzo26.Models;

public class PlayersViewModel
{
    public List<Player> Players { get; set; } = new();

    public string Search { get; set; } = string.Empty;
}