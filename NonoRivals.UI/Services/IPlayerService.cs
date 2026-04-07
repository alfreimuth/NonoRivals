using NonoRivals.BL.Models.Players;

namespace NonoRivals.UI.Services
{
    public interface IPlayerService
    {
        Task<Guid> CreatePlayerAsync(Player player);
        Task<Player> GetPlayerAsync(Guid id);
        Task<List<Player>> GetPlayersAsync();
        Task<AuthenticateResponseDto> AuthenticateAsync(string username, string password);
        void SetBearerToken(string token);
        void ClearBearerToken();
    }
}