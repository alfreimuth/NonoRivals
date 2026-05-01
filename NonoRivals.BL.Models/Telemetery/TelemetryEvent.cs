namespace NonoRivals.BL.Models.Telemetery
{
    public class TelemeteryEvent
    {
        public Puzzles.Difficulty Difficulty { get; set; }
        public Guid puzzleId { get; set; }
        public DateTime startTime { get; set; }
        public DateTime endTime { get; set; }
        public bool didCheat { get; set; } = false;
        public void start()
        {
            startTime = DateTime.UtcNow;
        }
        public void stop()
        {
            endTime = DateTime.UtcNow;
        }
    }
}
