namespace NonoRivals.BL.Models.Players
{
    public class Player
    {
        public Guid Id { get; set; }
        public string PlayerId { get; set; } = string.Empty;
        public  string Username { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public int Zip { get; set; }
        public DateOnly BirthDate { get; set; }
        public string password { get; set; } = string.Empty;
        public Guid? AgeBracketId { get; set; }
        public Guid? ZipBracketId { get; set; }
        public Guid? AgeZipBracketId { get; set; }
        public Guid? TournamentId { get; set; }
        public Guid? LeaderboardId { get; set; }
        public int? CurrentTournamentScore { get; set; }
        public int ThemeId { get; set; }
        public int League { get; set; }
        public int? PendingLeague { get; set; }
        public DateTime? PendingLeagueEffectiveDateUtc { get; set; }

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
    }
}
