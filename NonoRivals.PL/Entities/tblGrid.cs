using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static NonoRivals.PL.Entities.tblDifficulty;

namespace NonoRivals.PL.Entities
{
    public class tblGrid
    {
        public Guid Id { get; set; }
        public Guid DifficultyId { get; set; }
        
        public virtual ICollection<tblCell> Cells { get; set; }
        public virtual ICollection<tblClue> RowClues { get; set; }
        public virtual ICollection<tblClue> ColumnClues { get; set; }
        public tblDifficulty Difficulty { get; set; }
        public virtual tblPuzzle Puzzle { get; set; }
    }
}
