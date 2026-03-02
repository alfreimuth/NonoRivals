using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblTournament : IEntity
    {
        public Guid Id { get; set; }
        public int TAZBNumber { get; set; } // Tournament Age Zip Bracket Number used to know how many tournaments have been created for a specific age zip bracket
        public Guid AgeZipBracketId { get; set; }
        public int MaxPlayers { get; set; } = 10;
        public decimal PoolValue { get; set; }
        public Guid TournamentStatusId { get; set; }
        public Guid PlayerIds { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid PrizeSplitId { get; set; }
        public virtual tblAgeZipBracket AgeZipBracket { get; set; }
        public virtual ICollection<tblPlayer> Players { get; set; }
        public virtual ICollection<tblPrizeSplit> PrizeSplits { get; set; }
        public List<tblPrizeSplit> Prizes { get; set; } = new();
        public tblTournamentStatus Status { get; set; } 
    }
}
