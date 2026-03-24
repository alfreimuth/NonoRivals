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
        public int ClueType { get; set; } //Column or Row
        public required List<int> Values { get; set; } //Set for string so that they can be held like "1, 2" or "3, 1, 1" easy to parse back.
    }
}
