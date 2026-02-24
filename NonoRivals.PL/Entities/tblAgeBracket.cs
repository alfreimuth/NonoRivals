using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblAgeBracket : IEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
        public virtual ICollection<tblPlayer> PlayerIds { get; set; }
        public virtual ICollection<tblAgeZipBracket> AgeZipBrackets { get; set; }
    }
}
