using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblZipBracket : IEntity
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public int MinZip { get; set; }
        public int MaxZip { get; set; }
        public virtual ICollection<tblPlayer> PlayerIds { get; set; }
        public virtual ICollection<tblAgeZipBracket> AgeZipBrackets { get; set; }
    }
}
