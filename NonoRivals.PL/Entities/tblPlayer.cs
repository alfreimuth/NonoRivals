using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.PL.Entities
{
    public partial class tblPlayer : IEntity
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string? Email { get; set; }
        public int Zip { get; set; }
        public DateOnly BirthDate { get; set; }
        public string password { get; set; }
        public int Age
        {
            get
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                int age = today.Year - BirthDate.Year;
                if (BirthDate > today.AddYears(-age)) age--;
                return age;
            }
            set
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                int age = today.Year - BirthDate.Year;
                if (BirthDate > today.AddYears(-age)) age--;
            }
        }
        public int CurrentTournamentScore { get; set; }
        public int ThemeId { get; set; }
        public int League { get; set; }
        public int? PendingLeague { get; set; }
        public DateTime? PendingLeagueEffectiveDateUtc { get; set; }
        public Guid? TournamentId { get; set; }
        public Guid? LeaderboardId { get; set; }
        public Guid? AgeBracketId { get; set; }
        public Guid? ZipBracketId { get; set; }
        public Guid? AgeZipBracketId { get; set; }
        public virtual tblAgeBracket AgeBracket { get; set; }
        public virtual tblZipBracket ZipBracket { get; set; }
        public virtual tblAgeZipBracket? AgeZipBracket { get; set; }
        public virtual tblWallet Wallet { get; set; }
        public virtual tblFakePaymentProfile? FakePaymentProfile { get; set; }
        public virtual ICollection<tblPuzzleStorage> PuzzleStorages { get; set; } = new List<tblPuzzleStorage>();
        public virtual tblTournament Tournament { get; set; }
        public virtual tblLeaderboard Leaderboard { get; set; }
        public virtual ICollection<tblTelemeteryEvent> TelemetryEvents { get; set; }
        public virtual tblSubscription Subscription { get; set; }
    }
}
