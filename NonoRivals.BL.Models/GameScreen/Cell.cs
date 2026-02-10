namespace NonoRivals.BL.Models.GameScreen
{
    public partial class Cell
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int Value { get; set; } //Filled vs Unfilled vs. X-d vs. Error etc..
    }
}
