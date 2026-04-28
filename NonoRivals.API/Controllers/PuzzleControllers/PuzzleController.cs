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

                return Ok(MapPuzzleToDto(puzzle));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving puzzle");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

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
                    .OrderBy(g => EF.Functions.Random())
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

                return Ok(MapPuzzleToDto(puzzle));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving random puzzle");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPost("create/{gridSize}")]
        public ActionResult<PuzzleResponseDto> CreatePuzzle(int gridSize)
        {
            try
            {
                if (gridSize < 5 || gridSize > 30)
                    return BadRequest("Grid size must be between 5 and 30");

                var gridManager = new GridManager(gridSize);
                var blGrid = gridManager.CreateGrid();

                var response = new PuzzleResponseDto
                {
                    PuzzleId = Guid.NewGuid(),
                    GridSize = gridSize,
                    Difficulty = "Practice",
                    Cells = MapCellsToDto(blGrid.Cells),
                    IsChecked = false,
                    PuzzleErrors = 0,
                    PuzzleScore = 0
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating puzzle");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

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

    public class PuzzleResponseDto
    {
        public Guid PuzzleId { get; set; }
        public Guid? GridId { get; set; }
        public int GridSize { get; set; }
        public string Difficulty { get; set; } = "Practice";
        public List<CellDto> Cells { get; set; } = new();
        public bool IsChecked { get; set; }
        public int PuzzleErrors { get; set; }
        public int PuzzleScore { get; set; }
    }

    public class CellDto
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int Value { get; set; }
    }
}