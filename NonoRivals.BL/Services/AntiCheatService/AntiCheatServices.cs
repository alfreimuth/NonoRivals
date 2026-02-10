using System.Diagnostics;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.BL.Models.Telemetery;

namespace NonoRivals.BL.Services.AntiCheatServices
{
    public class AntiCheatServices
    {
        private readonly Stopwatch stopwatch = new Stopwatch();
        private TelemeteryEvent telemetery;
        private Puzzle currentPuzzle;

        public void StartPuzzle(Guid puzzleId, Difficulty difficulty)
        {
            telemetery = new TelemeteryEvent()
            {
                puzzleId = puzzleId,
                difficulty =difficulty

            };
            telemetery.start();
            stopwatch.Restart();
        }
        public TelemeteryEvent StopPuzzle()
        {
            stopwatch.Stop();
            telemetery.stop();//  if currentPuzzle.CompletionStatus = complete then stop the telemetery
            TimeSpan minTime = telemetery.difficulty switch
            {
                Difficulty.Practice => TimeSpan.FromSeconds(50),
                Difficulty.Easy => TimeSpan.FromMinutes(13),
                Difficulty.Normal => TimeSpan.FromMinutes(35),
                Difficulty.Hard => TimeSpan.FromMinutes(60)
            };
            if (stopwatch.Elapsed < minTime)
            {
                telemetery.didCheat= true;
            }
            return telemetery;                            
        }         
    }
}
