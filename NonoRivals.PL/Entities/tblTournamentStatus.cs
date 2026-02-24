using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblTournamentStatus : IEntity
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public virtual ICollection<tblTournament> Tournaments { get; set; }
    }
}
