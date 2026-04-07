using NonoRivals.BL.Models.Players;

namespace NonoRivals.UI.Services
{
    public class CurrentPlayerService
    {
        public Player? CurrentPlayer { get; private set; }

        public bool IsLoggedIn => CurrentPlayer != null;

        public void SetPlayer(Player player)
        {
            CurrentPlayer = player;
        }

        public void Clear()
        {
            CurrentPlayer = null;
        }
    }
}