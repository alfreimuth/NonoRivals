using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblCell : IEntity
    {
        public Guid Id { get; set; }
        public Guid GridId { get; set; }

        public int Row { get; set; }
        public int Column { get; set; }
        public enum Value
        {
            filled = 0,
            unfilled = 1,
            crossed = 2
        }
        public virtual tblGrid Grid { get; set; }
        public Value value { get; set; }
    }
}
