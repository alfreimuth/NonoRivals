using System.Net.Http.Json;

namespace NonoRivals.UI.Services
{
    /// <summary>
    /// Service to handle puzzle data retrieval from API
    /// </summary>
    public interface IPuzzleService
    {
        Task<PuzzleDto> GetPuzzleAsync(Guid puzzleId);
        Task<PuzzleDto> GetRandomPuzzleAsync(string difficulty);
        Task<PuzzleDto> CreatePuzzleAsync(int gridSize);
    }

    public class PuzzleService : IPuzzleService
    {
        private readonly HttpClient _httpClient;
        private const string ApiBaseUrl = "api/puzzle";

        public PuzzleService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Retrieve a specific puzzle by ID
        /// </summary>
        public async Task<PuzzleDto> GetPuzzleAsync(Guid puzzleId)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<PuzzleDto>($"{ApiBaseUrl}/{puzzleId}");
                return response ?? throw new InvalidOperationException("Puzzle not found");
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Failed to retrieve puzzle: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Retrieve a random puzzle by difficulty level
        /// </summary>
        public async Task<PuzzleDto> GetRandomPuzzleAsync(string difficulty)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<PuzzleDto>($"{ApiBaseUrl}/random/{difficulty}");
                return response ?? throw new InvalidOperationException("No puzzles found for difficulty");
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Failed to retrieve puzzle: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Create a new puzzle grid
        /// </summary>
        public async Task<PuzzleDto> CreatePuzzleAsync(int gridSize)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{ApiBaseUrl}/create/{gridSize}", (object?)null);
                if (!response.IsSuccessStatusCode)
                    throw new InvalidOperationException($"Failed to create puzzle: {response.StatusCode}");

                return await response.Content.ReadFromJsonAsync<PuzzleDto>() 
                    ?? throw new InvalidOperationException("Failed to deserialize puzzle");
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Failed to create puzzle: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// DTO matching PuzzleResponseDto from API
    /// </summary>
    public class PuzzleDto
    {
        public Guid PuzzleId { get; set; }
        public Guid? GridId { get; set; }
        public int GridSize { get; set; }
        public string Difficulty { get; set; } = "Practice";
        public List<CellDto> Cells { get; set; } = new();
        public bool IsChecked { get; set; } = false;
        public int PuzzleErrors { get; set; } = 0;
        public int PuzzleScore { get; set; } = 0;
    }

    /// <summary>
    /// DTO for cell data
    /// </summary>
    public class CellDto
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int Value { get; set; } // 0 = empty, 1 = filled
    }
}
