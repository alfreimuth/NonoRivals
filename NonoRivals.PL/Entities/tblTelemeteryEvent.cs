using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblTelemeteryEvent : IEntity
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }
        public Guid PuzzleId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool DidCheat { get; set; } = false;
        public virtual tblPlayer Player { get; set; }
        public virtual tblPuzzle Puzzle { get; set; }
    }
}
