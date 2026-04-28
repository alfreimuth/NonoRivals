using NonoRivals.BL.Models.Puzzles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblPuzzleStorage : IEntity
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }
        public Guid PuzzleId { get; set; }

        public int DifficultyId { get; set; }
        public virtual tblDifficulty Difficulty { get; set; }
        public bool IsActive { get; set; }
        public virtual tblPlayer Player { get; set; }
        public virtual tblPuzzle Puzzle { get; set;  }

        public string FilledCells { get; set; } = "";
        public string MarkedCells { get; set; } = "";
        public int Mistakes { get; set; }
        public int CurrentScore { get; set; }
    }
}
