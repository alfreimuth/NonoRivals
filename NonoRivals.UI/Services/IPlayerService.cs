using NonoRivals.BL.Models.Players;

namespace NonoRivals.UI.Services
{
    public interface IPlayerService
    {
        Task<Guid> CreatePlayerAsync(Player player);
        Task<Guid> RegisterPlayerAsync(RegisterPlayerRequestDto request);
        Task<Player> GetPlayerAsync(Guid id);
        Task<List<Player>> GetPlayersAsync();
        Task<SuspensionStatusDto> GetSuspensionStatusAsync(Guid playerId);
        Task<AuthenticateResponseDto> AuthenticateAsync(string username, string password);
        Task<SubscriptionSummaryDto> GetSubscriptionSummaryAsync(Guid playerId);
        Task<SubscriptionSummaryDto> ChangeSubscriptionTierAsync(Guid playerId, ChangeSubscriptionTierRequestDto request);
        void SetBearerToken(string token);
        void ClearBearerToken();
    }
}
