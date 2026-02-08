namespace NonoRivals.BL.Models.GameScreen
{
    public class Grid
    {
        public Cell[,] Cells { get; set; } 
        public List<Clue> RowClues { get; set; } 
        public List<Clue> ColumnClues { get; set; }
    }
}
