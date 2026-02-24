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
                difficulty = difficulty

            };
            Telemetery.start();
            stopwatch.Restart();
        }
        public TelemeteryEvent StopPuzzle()
        {
            stopwatch.Stop();
            Telemetery?.stop();
            TimeSpan minTime = Telemetery?.difficulty switch
            {
                Difficulty.Practice => TimeSpan.FromSeconds(50),
                Difficulty.Easy => TimeSpan.FromMinutes(13),
                Difficulty.Normal => TimeSpan.FromMinutes(35),
                Difficulty.Hard => TimeSpan.FromMinutes(60)
            };
            if (stopwatch.Elapsed < minTime)
            {
                Telemetery.didCheat= true;
            }
            return Telemetery;                            
        }         
    }
}
