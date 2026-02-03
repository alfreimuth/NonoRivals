using NonoRivals.BL.Models.Tournaments;

public class Division
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AgeBracket { get; set; } = string.Empty;
    public string ZipBracket { get; set; } = string.Empty;

    public int MinAge { get; set; }
    public int MaxAge { get; set; }
    public int MinZip { get; set; }
    public int MaxZip { get; set; }

    public int MaxPlayers { get; set; } = 10;
    public int GroupNumber { get; set; } = 1;
    public decimal PoolValue { get; set; }
    public List<TournamentPrize> Prizes { get; set; } = new();
}
