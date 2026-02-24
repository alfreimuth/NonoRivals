using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblPrizeSplit : IEntity
    {
        public Guid Id { get; set; }
        public int Place { get; set; }
        public decimal Percent { get; set; }
        public Guid TournamentId { get; set; }
        public virtual tblTournament Tournament { get; set; }
    }
}
