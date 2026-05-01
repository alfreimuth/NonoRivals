using System.Diagnostics;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.BL.Models.Telemetery;

namespace NonoRivals.BL.Services.AntiCheatServices
{
    public class AntiCheatServices
    {
        private readonly Stopwatch stopwatch = new Stopwatch();
        private TelemeteryEvent? Telemetery;

        public void StartPuzzle(Guid puzzleId, Difficulty difficulty)
        {
            Telemetery = new TelemeteryEvent()
            {
                puzzleId = puzzleId,
                Difficulty = difficulty
            };
            Telemetery.start();
            stopwatch.Restart();
        }
        public TelemeteryEvent StopPuzzle()
        {
            if (Telemetery == null)
                throw new InvalidOperationException("Cannot stop telemetry before a puzzle has started.");

            stopwatch.Stop();
            Telemetery.stop();
            Telemetery.didCheat = IsSolveSuspicious(
                Telemetery.Difficulty,
                Telemetery.startTime,
                Telemetery.endTime);

            return Telemetery;
        }

        public bool IsSolveSuspicious(Difficulty difficulty, DateTime startTimeUtc, DateTime endTimeUtc)
        {
            if (endTimeUtc < startTimeUtc)
                return false;

            TimeSpan elapsed = endTimeUtc - startTimeUtc;
            TimeSpan minTime = difficulty switch
            {
                Difficulty.Practice => TimeSpan.FromSeconds(50),
                Difficulty.Easy => TimeSpan.FromMinutes(13),
                Difficulty.Normal => TimeSpan.FromMinutes(35),
                Difficulty.Hard => TimeSpan.FromMinutes(60),
                _ => TimeSpan.Zero
            };

            return elapsed < minTime;
        }
    }
}
