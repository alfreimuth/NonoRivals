namespace NonoRivals.BL.Models.Puzzles
{
    public class Grid
    {
        public Cell[,] Cells { get; set; }


        public Difficulty difficulty;        // Could be calculated based on clues or set externally   



    }
}
