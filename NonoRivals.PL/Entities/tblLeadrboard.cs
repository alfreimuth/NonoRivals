using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblLeaderboard : IEntity
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }
        public Guid TournamentId { get; set; }
        public int Score { get; set; }
        public virtual ICollection<tblPlayer> Players { get; set; }
        public virtual tblTournament Tournament { get; set; }
    }
}
