namespace NonoRivals.BL.Models.Puzzles
{
    public partial class Cell
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public enum Value { 
            filled,
            unfilled,
            crossed
        }
    }
}
