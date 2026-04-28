using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NonoRivals.BL;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.PL.Entities;

namespace NonoRivals.BL.Managers.PuzzleManagers
{
    public class GridManager : GenericManager<tblGrid>
    {
        private readonly CellManager _cellManager = new CellManager();
        private readonly Random _random = new Random();

        private int GridSize;

        public GridManager(DbContextOptions<NonoRivalsEntities> options)
            : base(options)
        {
        }

        public GridManager(
            int gridSize,
            DbContextOptions<NonoRivalsEntities> options,
            ILogger logger)
            : base(options, logger)
        {
            GridSize = gridSize;
        }

        public GridManager(int gridSize)
        {
            GridSize = gridSize;
        }

        public Grid CreateGrid()
        {
            var grid = new Grid
            {
                Cells = new Cell[GridSize, GridSize]
            };

            double fillProbability = _random.NextDouble() * 0.3 + 0.5;

            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    int value = _random.NextDouble() < fillProbability ? 1 : 0;
                    grid.Cells[r, c] = _cellManager.CreateCell(r, c, value);
                }
            }

            return grid;
        }

        public async Task<Guid> InsertAsync(Grid grid, Difficulty difficulty, bool rollback = false)
        {
            using var dc = new NonoRivalsEntities(options);

            var entity = new tblGrid
            {
                Id = Guid.NewGuid(),
                DifficultyId = (int)difficulty,
                Cells = new List<tblCell>()
            };

            for (int r = 0; r < grid.Cells.GetLength(0); r++)
            {
                for (int c = 0; c < grid.Cells.GetLength(1); c++)
                {
                    var cell = grid.Cells[r, c];

                    entity.Cells.Add(new tblCell
                    {
                        Row = cell.Row,
                        Column = cell.Column,
                        Value = cell.Value
                    });
                }
            }

            dc.tblGrids.Add(entity);
            await dc.SaveChangesAsync();

            return entity.Id;
        }
    }
}