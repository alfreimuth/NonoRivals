using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public class tblPlayer
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Zip { get; set; }
        public DateOnly BirthDate { get; set; }
        public string password { get; set; } = string.Empty;
        public int Age
        {
            get
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                int age = today.Year - BirthDate.Year;
                if (BirthDate > today.AddYears(-age)) age--;
                return age;
            }
        }
        public int CurrentTournamentScore { get; set; }
        public int ThemeId { get; set; }
        public Guid TournamentId { get; set; }
        public Guid LeaderboardId { get; set; }
        public virtual tblAgeBracket AgeBracket { get; set; }
        public virtual tblZipBracket ZipBracket { get; set; }
        public virtual tblAgeZipBracket AgeZipBracket { get; set; }
        public virtual tblWallet Wallet { get; set; }
        public virtual tblTournament Tournament { get; set; }
        public virtual tblLeaderboard Leaderboard { get; set; }
        public virtual tblPuzzleStorage PuzzleStorage { get; set; }
        public virtual ICollection<tblTelemeteryEvent> TelemetryEvents { get; set; }
        public virtual tblSubscription Subscription { get; set; }
    }
}
