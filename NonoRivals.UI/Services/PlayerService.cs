using NonoRivals.BL.Models.Players;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace NonoRivals.UI.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly HttpClient _httpClient;
        private const string ApiBaseUrl = "api/player";

        public PlayerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Guid> CreatePlayerAsync(Player player)
        {
            var response = await _httpClient.PostAsJsonAsync(ApiBaseUrl, player);

            if (!response.IsSuccessStatusCode)
            {
                var text = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Failed to create player: {text}");
            }

            var id = await response.Content.ReadFromJsonAsync<Guid>();
            return id;
        }

        public async Task<Guid> RegisterPlayerAsync(RegisterPlayerRequestDto request)
        {
            var response = await _httpClient.PostAsJsonAsync($"{ApiBaseUrl}/register", request);

            if (!response.IsSuccessStatusCode)
            {
                var text = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Failed to register player: {text}");
            }

            var id = await response.Content.ReadFromJsonAsync<Guid>();
            return id;
        }

        public async Task<Player> GetPlayerAsync(Guid id)
        {
            var player = await _httpClient.GetFromJsonAsync<Player>($"{ApiBaseUrl}/{id}");
            return player ?? throw new InvalidOperationException("Player not found.");
        }

        public async Task<List<Player>> GetPlayersAsync()
        {
            var players = await _httpClient.GetFromJsonAsync<List<Player>>(ApiBaseUrl);
            return players ?? new List<Player>();
        }

        public async Task<SuspensionStatusDto> GetSuspensionStatusAsync(Guid playerId)
        {
            var status = await _httpClient.GetFromJsonAsync<SuspensionStatusDto>(
                $"{ApiBaseUrl}/{playerId}/suspension-status");

            return status ?? new SuspensionStatusDto();
        }

        public async Task<AuthenticateResponseDto> AuthenticateAsync(string username, string password)
        {
            var request = new AuthenticateRequestDto
            {
                Username = username,
                Password = password
            };

            var response = await _httpClient.PostAsJsonAsync($"{ApiBaseUrl}/authenticate", request);

            if (!response.IsSuccessStatusCode)
            {
                var text = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Login failed: {text}");
            }

            var auth = await response.Content.ReadFromJsonAsync<AuthenticateResponseDto>();
            return auth ?? throw new InvalidOperationException("Invalid auth response.");
        }

        public async Task<SubscriptionSummaryDto> GetSubscriptionSummaryAsync(Guid playerId)
        {
            var summary = await _httpClient.GetFromJsonAsync<SubscriptionSummaryDto>($"api/subscription/player/{playerId}");
            return summary ?? throw new InvalidOperationException("Subscription summary not found.");
        }

        public async Task<SubscriptionSummaryDto> ChangeSubscriptionTierAsync(Guid playerId, ChangeSubscriptionTierRequestDto request)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/subscription/player/{playerId}/change-tier", request);

            if (!response.IsSuccessStatusCode)
            {
                var text = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Failed to update subscription: {text}");
            }

            var summary = await response.Content.ReadFromJsonAsync<SubscriptionSummaryDto>();
            return summary ?? throw new InvalidOperationException("Invalid subscription update response.");
        }

        public void SetBearerToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public void ClearBearerToken()
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
    }

    public class SuspensionStatusDto
    {
        public bool IsSuspended { get; set; }
        public DateTime? SuspensionEndsAtUtc { get; set; }
        public int RemainingSeconds { get; set; }
        public string Reason { get; set; } = "cheating or other account problems";
    }
}
