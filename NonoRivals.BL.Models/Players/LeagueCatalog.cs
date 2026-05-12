namespace NonoRivals.BL.Models.Players
{
    public static class LeagueCatalog
    {
        public const int Bronze = 0;
        public const int Silver = 1;
        public const int Gold = 2;
        public const int Diamond = 3;

        public static readonly IReadOnlyList<LeagueDefinition> All =
        [
            new(Bronze, "Bronze League", "Bronze League Subscription", "$4.99 / biweekly", "$40", 4.99m, 40m),
            new(Silver, "Silver League", "Silver League Subscription", "$8.99 / biweekly", "$95", 8.99m, 95m),
            new(Gold, "Gold League", "Gold League Subscription", "$12.99 / biweekly", "$170", 12.99m, 170m),
            new(Diamond, "Diamond League", "Diamond League Subscription", "$17.99 / biweekly", "$275", 17.99m, 275m)
        ];

        public static bool IsValid(int league)
        {
            return league >= Bronze && league <= Diamond;
        }

        public static LeagueDefinition Get(int league)
        {
            return All.FirstOrDefault(l => l.Id == league) ?? All[Bronze];
        }
    }

    public sealed record LeagueDefinition(
        int Id,
        string LeagueName,
        string PlanName,
        string PriceLabel,
        string TopPrizeLabel,
        decimal WeeklyPrice,
        decimal WeeklyTopPrize);
}
