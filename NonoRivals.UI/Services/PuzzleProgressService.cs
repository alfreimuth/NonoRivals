using System.Net.Http.Json;
namespace NonoRivals.UI.Services
{
    public interface IPuzzleProgressService
    {
        Task StartTelemetryAsync(Guid puzzleId);
        Task SaveProgressAsync(
            Guid puzzleId,
            HashSet<int> filledCells,
            HashSet<int> markedCells,
            int mistakes,
            int currentScore);

        Task<PuzzleStorageDto?> GetByPuzzleIdAsync(Guid puzzleId);
        Task<CompletePuzzleResultDto> CompletePuzzleAsync(Guid puzzleId, int finalScore);
    }

    public class PuzzleProgressService : IPuzzleProgressService
    {
        private readonly HttpClient _httpClient;

        public PuzzleProgressService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task StartTelemetryAsync(Guid puzzleId)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/puzzlestorage/start-telemetry",
                new
                {
                    PuzzleId = puzzleId
                });

            response.EnsureSuccessStatusCode();
        }

        public async Task<CompletePuzzleResultDto> CompletePuzzleAsync(Guid puzzleId, int finalScore)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                    "api/puzzlestorage/complete",
                    new
                    {
                        PuzzleId = puzzleId,
                        FinalScore = finalScore
                    });

                if (!response.IsSuccessStatusCode)
                {
                    return new CompletePuzzleResultDto
                    {
                        Success = false,
                        Message = $"Complete puzzle failed with status {response.StatusCode}."
                    };
                }

                return await response.Content.ReadFromJsonAsync<CompletePuzzleResultDto>()
                    ?? new CompletePuzzleResultDto
                    {
                        Success = false,
                        Message = "Invalid completion response."
                    };
            }
            catch (Exception ex)
            {
                return new CompletePuzzleResultDto
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<PuzzleStorageDto?> GetByPuzzleIdAsync(Guid puzzleId)
        {
            var response = await _httpClient.GetAsync(
                $"api/puzzlestorage/by-puzzle/{puzzleId}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<PuzzleStorageDto>();
        }

        public async Task SaveProgressAsync(
    Guid puzzleId,
    HashSet<int> filledCells,
    HashSet<int> markedCells,
    int mistakes,
    int currentScore)
        {
            var request = new PuzzleProgressDto
            {
                PuzzleId = puzzleId,
                FilledCells = string.Join(",", filledCells.OrderBy(x => x)),
                MarkedCells = string.Join(",", markedCells.OrderBy(x => x)),
                Mistakes = mistakes,
                CurrentScore = currentScore
            };

            var response = await _httpClient.PostAsJsonAsync(
                "api/puzzlestorage/save-progress",
                request);

            response.EnsureSuccessStatusCode();
        }
    }

    public class PuzzleProgressDto
    {
        public Guid PuzzleId { get; set; }
        public string FilledCells { get; set; } = "";
        public string MarkedCells { get; set; } = "";
        public int Mistakes { get; set; }
        public int CurrentScore { get; set; }
    }

    public class PuzzleStorageDto
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }
        public Guid PuzzleId { get; set; }
        public int DifficultyId { get; set; }
        public bool IsActive { get; set; }
        public string FilledCells { get; set; } = "";
        public string MarkedCells { get; set; } = "";
        public int Mistakes { get; set; }
        public int CurrentScore { get; set; }
    }

    public class CompletePuzzleResultDto
    {
        public bool Success { get; set; }
        public bool DidCheat { get; set; }
        public int SuspensionSeconds { get; set; }
        public string? Message { get; set; }
    }
}
