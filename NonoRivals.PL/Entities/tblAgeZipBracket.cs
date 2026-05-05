using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblAgeZipBracket : IEntity
    {
        public Guid Id { get; set; }
        public Guid AgeBracketId { get; set; }
        public Guid ZipBracketId { get; set; }
        public int League { get; set; }
        public virtual ICollection<tblPlayer>? PlayerIds { get; set; }
        public virtual tblAgeBracket AgeBracket { get; set; }
        public virtual tblZipBracket ZipBracket { get; set; }
        public virtual ICollection<tblTournament> Tournaments { get; set; }
    }
}
