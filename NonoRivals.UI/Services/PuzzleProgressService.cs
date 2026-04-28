using System.Net.Http.Json;
namespace NonoRivals.UI.Services
{
    public interface IPuzzleProgressService
    {
        Task SaveProgressAsync(
            Guid puzzleId,
            HashSet<int> filledCells,
            HashSet<int> markedCells,
            int mistakes,
            int currentScore);

        Task<PuzzleStorageDto?> GetByPuzzleIdAsync(Guid puzzleId);
        Task<bool> CompletePuzzleAsync(Guid puzzleId, int finalScore);
    }

    public class PuzzleProgressService : IPuzzleProgressService
    {
        private readonly HttpClient _httpClient;

        public PuzzleProgressService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> CompletePuzzleAsync(Guid puzzleId, int finalScore)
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

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CompletePuzzleAsync failed: {ex.Message}");
                return false;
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
}