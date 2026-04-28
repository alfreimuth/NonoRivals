using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NonoRivals.BL.Managers.PuzzleManagers;
using NonoRivals.PL.Data;
using Microsoft.AspNetCore.Authorization;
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
                    .Where(g => g.DifficultyId == difficulty.Id)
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
        [Authorize]
        [HttpPost("create/{gridSize}")]
        public async Task<ActionResult<PuzzleResponseDto>> CreatePuzzle(int gridSize)
        {
            try
            {
                if (gridSize < 5 || gridSize > 30)
                    return BadRequest("Grid size must be between 5 and 30.");

                var playerIdClaim = User.FindFirst("id")?.Value;
                if (!Guid.TryParse(playerIdClaim, out var playerId))
                    return Unauthorized("Invalid or missing player id in token.");

                var playerExists = await _context.tblPlayers.AnyAsync(p => p.Id == playerId);
                if (!playerExists)
                    return Unauthorized("Player not found.");

                var practiceDifficulty = await _context.tblDifficulties
                    .FirstOrDefaultAsync(d => d.Name == "Practice");

                if (practiceDifficulty == null)
                    return StatusCode(StatusCodes.Status500InternalServerError, "Practice difficulty not found.");

                var gridManager = new GridManager(gridSize);
                var blGrid = gridManager.CreateGrid();

                var puzzleStorage = new tblPuzzleStorage
                {
                    Id = Guid.NewGuid()
                };

                var grid = new tblGrid
                {
                    Id = Guid.NewGuid(),
                    DifficultyId = practiceDifficulty.Id,
                    Difficulty = practiceDifficulty,
                    Cells = new List<tblCell>()
                };

                for (int row = 0; row < blGrid.Cells.GetLength(0); row++)
                {
                    for (int col = 0; col < blGrid.Cells.GetLength(1); col++)
                    {
                        var blCell = blGrid.Cells[row, col];

                        grid.Cells.Add(new tblCell
                        {
                            Row = blCell.Row,
                            Column = blCell.Column,
                            Value = blCell.Value
                        });
                    }
                }

                var puzzle = new tblPuzzle
                {
                    Id = Guid.NewGuid(),
                    PlayerId = playerId,
                    PuzzleStorageId = puzzleStorage.Id,
                    PuzzleStorage = puzzleStorage,
                    GridId = grid.Id,
                    Grid = grid,
                    IsChecked = false,
                    PuzzleErrors = 0,
                    PuzzleScore = 0
                };

                _context.tblPuzzleStorages.Add(puzzleStorage);
                _context.tblGrids.Add(grid);
                _context.tblPuzzles.Add(puzzle);

                await _context.SaveChangesAsync();

                var response = new PuzzleResponseDto
                {
                    PuzzleId = puzzle.Id,
                    GridId = grid.Id,
                    GridSize = gridSize,
                    Difficulty = practiceDifficulty.Name,
                    Cells = grid.Cells.Select(c => new CellDto
                    {
                        Row = c.Row,
                        Column = c.Column,
                        Value = c.Value
                    }).ToList(),
                    IsChecked = puzzle.IsChecked,
                    PuzzleErrors = puzzle.PuzzleErrors,
                    PuzzleScore = puzzle.PuzzleScore
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating puzzle for grid size {GridSize}", gridSize);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating the puzzle.");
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
                GridSize = cells.Count > 0 ? (int)Math.Sqrt(cells.Count) : 0,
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
