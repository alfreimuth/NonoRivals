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
        public virtual ICollection<tblPuzzle> Puzzles { get; set; }
        public virtual tblPlayer Player { get; set; }
    }
}
