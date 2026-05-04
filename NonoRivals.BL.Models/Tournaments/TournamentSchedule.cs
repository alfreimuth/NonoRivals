namespace NonoRivals.BL.Models.Tournaments
{
    public static class TournamentSchedule
    {
        private static readonly TimeZoneInfo CentralTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time");

        // Shared anchor so every tournament cycle aligns to the same 2-week boundary.
        private static readonly DateTime CycleAnchorLocal =
            new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Unspecified);

        public static DateTime GetCurrentCycleStartUtc(DateTime utcNow)
        {
            var localNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc), CentralTimeZone);
            var localMidnight = localNow.Date;
            var daysSinceAnchor = (int)Math.Floor((localMidnight - CycleAnchorLocal).TotalDays);
            var cycleOffsetDays = daysSinceAnchor >= 0
                ? (daysSinceAnchor / 14) * 14
                : ((daysSinceAnchor - 13) / 14) * 14;

            var cycleStartLocal = CycleAnchorLocal.AddDays(cycleOffsetDays);
            return TimeZoneInfo.ConvertTimeToUtc(cycleStartLocal, CentralTimeZone);
        }

        public static DateTime GetNextCycleStartUtc(DateTime utcNow)
        {
            return GetCurrentCycleStartUtc(utcNow).AddDays(14);
        }

        public static bool IsFullCycleTournament(DateTime startUtc, DateTime endUtc)
        {
            var duration = endUtc - startUtc;
            return duration >= TimeSpan.FromDays(13.9);
        }
    }
}
