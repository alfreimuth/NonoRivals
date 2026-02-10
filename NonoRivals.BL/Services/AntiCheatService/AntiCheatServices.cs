using System.Diagnostics;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.BL.Models.Telemetery;

namespace NonoRivals.BL.Services.AntiCheatServices
{
    public class AntiCheatServices
    {
        private readonly Stopwatch stopwatch = new Stopwatch();
        private TelemeteryEvent telemetery;
        
        public void StartPuzzle(int puzzleId, Difficulty difficulty)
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
            telemetery.stop();
            TimeSpan minTime = telemetery.difficulty switch
            {
                Difficulty.Practice => TimeSpan.FromSeconds(50),
                Difficulty.Easy => TimeSpan.FromMinutes(15),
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
