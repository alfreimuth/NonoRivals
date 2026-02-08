namespace NonoRivals.BL.Models.GameScreen
{
    public class Cell
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int Value { get; set; } //Filled vs Unfilled
        public int[,] Location { get { return new int[,] { { Row, Column } }; } } 
        //I need to be walked through the logic on Location because I feel like we already have this information stored in the fields row and column themselves.
        //Also, might need CellState to determine if cell is filled, x-d, empty, and error. Unless we're keeping this somewhere else.
    }
}
