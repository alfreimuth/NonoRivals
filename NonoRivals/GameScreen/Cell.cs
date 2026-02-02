namespace NonoRivals.BL.Models.GameScreen
{
    public class Cell
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int Value { get; set; }
        public int[,] Location { get { return new int[,] { { Row, Column } }; } }
    }
}
