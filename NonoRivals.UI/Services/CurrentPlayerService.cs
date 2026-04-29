using NonoRivals.BL.Models.Players;
namespace NonoRivals.UI.Services;
public class CurrentPlayerService
{
    private Player? _currentPlayer;

    public void SetPlayer(Player player)
    {
        _currentPlayer = player;
    }

    public string LeagueName { get; set; } = "Bronze League";
    public Task<Player?> GetCurrentPlayerAsync()
    {
        return Task.FromResult(_currentPlayer);
    }
    public void Clear()
    {
        _currentPlayer = null;
    }
}