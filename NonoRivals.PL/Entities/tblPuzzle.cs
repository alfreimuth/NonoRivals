using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblPuzzle : IEntity
    {
        public Guid Id { get; set; }
        public enum CompletionStatus
        {
            incomplete,
            complete
        }
        public bool IsChecked { get; set; } = false;
        public int PuzzleErrors { get; set; }
        public int PuzzleScore { get; set; }
        public Guid PuzzleStorageId { get; set; }
        public Guid GridId { get; set; }
        public virtual tblGrid Grid { get; set; }
        public virtual tblPuzzleStorage PuzzleStorage { get; set; }
        public virtual tblTelemeteryEvent TelemetryEvent { get; set; }

        public Guid PlayerId { get; set; }
        public virtual tblPlayer Player { get; set; }

        public ICollection<tblClue> RowClues { get; set; }
        public ICollection<tblClue> ColumnClues { get; set; }
    }
}
