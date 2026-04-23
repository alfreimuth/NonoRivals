using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NonoRivals.BL.Managers.PuzzleManagers;
using NonoRivals.PL.Data;
using NonoRivals.PL.Entities;

namespace NonoRivals.API.Controllers.PuzzleControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PuzzleController : ControllerBase
    {
        private readonly NonoRivalsEntities _context;
        private readonly ILogger<PuzzleController> _logger;

        public PuzzleController(NonoRivalsEntities context, ILogger<PuzzleController> logger)
        {
            _context = context;
            _logger = logger;
        }
        

        /// <summary>
        /// Get a puzzle with all related grid and cell data
        /// </summary>
        [HttpGet("{puzzleId}")]
        public async Task<ActionResult<PuzzleResponseDto>> GetPuzzle(Guid puzzleId)
        {
            try
            {
                var puzzle = await _context.tblPuzzles
                    .Include(p => p.Grid)
                    .ThenInclude(g => g.Cells)
                    .Include(p => p.Grid)
                    .ThenInclude(g => g.Difficulty)
                    .FirstOrDefaultAsync(p => p.Id == puzzleId);

                if (puzzle == null)
                    return NotFound($"Puzzle with id {puzzleId} not found");

                var response = MapPuzzleToDto(puzzle);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving puzzle");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Get a random puzzle by difficulty
        /// </summary>
        [HttpGet("random/{difficultyName}")]
        public async Task<ActionResult<PuzzleResponseDto>> GetRandomPuzzle(string difficultyName)
        {
            try
            {
                var difficulty = await _context.tblDifficulties
                    .FirstOrDefaultAsync(d => d.Name.ToLower() == difficultyName.ToLower());

                if (difficulty == null)
                    return NotFound($"Difficulty '{difficultyName}' not found");

                var grid = await _context.tblGrids
                    .Include(g => g.Cells)
                    .Include(g => g.Difficulty)
                    .Where(g => g.DifficultyId == difficulty.Ids)
                    .OrderBy(x => EF.Functions.Random())
                    .FirstOrDefaultAsync();

                if (grid == null)
                    return NotFound($"No grids found for difficulty '{difficultyName}'");

                var puzzle = new tblPuzzle
                {
                    Id = Guid.NewGuid(),
                    GridId = grid.Id,
                    Grid = grid,
                    IsChecked = false,
                    PuzzleErrors = 0,
                    PuzzleScore = 0
                };

                var response = MapPuzzleToDto(puzzle);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving random puzzle");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Create a new puzzle grid and return it for play
        /// </summary>
        [HttpPost("create/{gridSize}")]
        public ActionResult<PuzzleResponseDto> CreatePuzzle(int gridSize)
        {
            
            try
            {
                // Validate grid size
                if (gridSize < 5 || gridSize > 30)
                    return BadRequest("Grid size must be between 5 and 30");

                // Create grid using GridManager
                var gridManager = new GridManager(gridSize);
                var blGrid = gridManager.CreateGrid();

                // Map BL Grid to response DTO
                var response = new PuzzleResponseDto
                {
                    PuzzleId = Guid.NewGuid(),
                    GridSize = gridSize,
                    Difficulty = "Practice",
                    Cells = MapCellsToDto(blGrid.Cells)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating puzzle");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        public async Task<ActionResult<PuzzleResponseDto>> getPuzzleById(Guid puzzleId)
        {
            try
            {
                var puzzle = await _context.tblPuzzles
                    .Include(p => p.Grid)
                    .ThenInclude(g => g.Cells)
                    .Include(p => p.Grid)
                    .ThenInclude(g => g.Difficulty)
                    .FirstOrDefaultAsync(p => p.Id == puzzleId);
                if (puzzle == null)
                    return NotFound($"Puzzle with id {puzzleId} not found");
                var response = MapPuzzleToDto(puzzle);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving puzzle");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Map database puzzle entity to DTO for UI consumption
        /// </summary>
        private PuzzleResponseDto MapPuzzleToDto(tblPuzzle puzzle)
        {
            var cells = puzzle.Grid?.Cells?.Select(c => new CellDto
            {
                Row = c.Row,
                Column = c.Column,
                Value = c.Value
            }).ToList() ?? new List<CellDto>();

            return new PuzzleResponseDto
            {
                PuzzleId = puzzle.Id,
                GridId = puzzle.GridId,
                GridSize = (int)Math.Sqrt(cells.Count),
                Difficulty = puzzle.Grid?.Difficulty?.Name ?? "Unknown",
                Cells = cells,
                IsChecked = puzzle.IsChecked,
                PuzzleErrors = puzzle.PuzzleErrors,
                PuzzleScore = puzzle.PuzzleScore
            };
        }

        /// <summary>
        /// Map BL Grid cells (2D array) to flat DTO list
        /// </summary>
        private List<CellDto> MapCellsToDto(object cellArray)
        {
            var cells = new List<CellDto>();
            
            if (cellArray is not NonoRivals.BL.Models.Puzzles.Cell[,] grid)
                return cells;

            for (int row = 0; row < grid.GetLength(0); row++)
            {
                for (int col = 0; col < grid.GetLength(1); col++)
                {
                    var cell = grid[row, col];
                    cells.Add(new CellDto
                    {
                        Row = cell.Row,
                        Column = cell.Column,
                        Value = cell.Value
                    });
                }
            }

            return cells;
        }
    }

    /// <summary>
    /// DTO for puzzle response to UI
    /// </summary>
    public class PuzzleResponseDto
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
    /// DTO for individual cell
    /// </summary>
    public class CellDto
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int Value { get; set; } // 0 = empty, 1 = filled
    }
}
