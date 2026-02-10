using System.Diagnostics;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.BL.Models.Telemetery;

namespace NonoRivals.BL.Services.AntiCheatServices
{
    public class AntiCheatServices
    {
        private readonly Stopwatch stopwatch = new Stopwatch();
        private TelemetryEvent? telemetry;
        
        public void StartPuzzle(Guid puzzleId, Difficulty difficulty)
        {
            telemetry = new TelemetryEvent()
            {
                puzzleId = puzzleId,
                difficulty = difficulty

            };
            telemetry.start();
            stopwatch.Restart();
        }
        public TelemetryEvent StopPuzzle()
        {
            stopwatch.Stop();
            telemetry?.stop();
            TimeSpan minTime = telemetry?.difficulty switch
            {
                Difficulty.Practice => TimeSpan.FromSeconds(50),
                Difficulty.Easy => TimeSpan.FromMinutes(15),
                Difficulty.Normal => TimeSpan.FromMinutes(35),
                Difficulty.Hard => TimeSpan.FromMinutes(60)
            };
            if (stopwatch.Elapsed < minTime)
            {
                telemetry.didCheat= true;
            }
            return telemetry;                            
        }         
    }
}
