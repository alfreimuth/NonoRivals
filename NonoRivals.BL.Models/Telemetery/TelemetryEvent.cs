namespace NonoRivals.BL.Models.Telemetery
{
    public class TelemetryEventtt
    {
        public Puzzles.Difficulty difficulty;
        public Guid puzzleId { get; set; }
        public DateTime startTime { get; set; }
        public DateTime endTime { get; set; }
        public bool didCheat { get; set; } = false;
        public void start()
        {
            startTime = DateTime.Now;
        }
        public void stop()
        {
            endTime = DateTime.Now;
        }
    }
}
