using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.PL.Data;
using NonoRivals.PL.Entities;

namespace NonoRivals.BL.Managers.PuzzleManagers
{
    public class ClueManager : GenericManager<tblClue>
    {
        public ClueManager()
        {
        }

        public ClueManager(DbContextOptions<NonoRivalsEntities> options)
            : base(options)
        {
        }

        public ClueManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger)
        {
        }

        public List<Clue> CountClueValues(Cell[,] cells, bool byColumn)
        {
            int length = cells.GetLength(0);
            var clues = new List<Clue>();

            for (int i = 0; i < length; i++)
            {
                var values = new List<int>();
                int count = 0;

                for (int j = 0; j < length; j++)
                {
                    var cell = byColumn ? cells[j, i] : cells[i, j];

                    if (cell.Value == 1)
                    {
                        count++;
                    }
                    else if (count > 0)
                    {
                        values.Add(count);
                        count = 0;
                    }
                }

                if (count > 0)
                    values.Add(count);

                if (values.Count == 0)
                    values.Add(0);

                clues.Add(new Clue
                {
                    Index = i,
                    Values = values
                });
            }

            return clues;
        }

        public async Task<List<Clue>> LoadAsync()
        {
            var rows = await base.LoadAsync();

            return rows.Select(e => new Clue
            {
                Id = e.Id,
                GridId = e.GridId,
                Index = e.Index,
                ClueType = e.ClueType,
                Values = e.Values
            }).ToList();
        }

        public async Task<List<Clue>> LoadByGridIdAsync(Guid gridId)
        {
            var rows = await base.LoadAsync(c => c.GridId == gridId);

            return rows.Select(e => new Clue
            {
                Id = e.Id,
                GridId = e.GridId,
                Index = e.Index,
                ClueType = e.ClueType,
                Values = e.Values
            }).ToList();
        }
    }
}