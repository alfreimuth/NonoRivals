using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblClue : IEntity
    {
        public Guid Id { get; set; }
        public Guid GridId { get; set; }
        public int Index { get; set; }
        public string ClueType { get; set; } // "Row" or "Column"
        public string Values { get; set; } // Stored as JSON: "[3,9,1]"
        public virtual tblGrid Grid { get; set; }
    }
}
