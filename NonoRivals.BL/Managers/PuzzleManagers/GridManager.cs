using NonoRivals.BL;
using NonoRivals.BL.Managers.PuzzleManagers;
using NonoRivals.BL.Models.Puzzles;

public class GridManager : GenericManager<tblGrid>
{
    private readonly CellManager _cellManager = new CellManager();
    private readonly Random _random = new Random();

    private int GridSize;

    public GridManager(DbContextOptions<NonoRivalsEntities> options)
        : base(options)
    {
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
        tblGrid entity = Map<Grid, tblGrid>(grid);

        entity.Id = Guid.NewGuid();
        entity.DifficultyId = (int)difficulty;

        return await base.InsertAsync(entity, null, rollback);
    }
}