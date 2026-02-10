namespace NonoRivals.BL.Models.GameScreen
{
    public partial class Cell
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int Value { get; set; } //Filled vs Unfilled vs. X-d vs. Error etc..
        public int[,] Location { get { return new int[,] { { Row, Column } }; } } // Just a calculated value incase you dont want to use row and column separately
    }
}
