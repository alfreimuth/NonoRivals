using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static NonoRivals.BL.Services.AntiCheatServices.TelemeteryServices;

namespace NonoRivals.BL.Services.AntiCheatServices
{
    public class AntiCheatServices
    {
        private readonly Stopwatch stopwatch = new Stopwatch();
        private TelemeteryServices telemetery;
        
        public void StartPuzzle(int puzzleId, PuzzleDifficulty difficulty)
        {
            telemetery = new TelemeteryServices()
            {
                puzzleId = puzzleId,
                difficulty =difficulty

            };
            telemetery.start();
            stopwatch.Restart();
        }
        public TelemeteryServices StopPuzzle()
        {
            stopwatch.Stop();
            telemetery.stop();
            TimeSpan minTime = telemetery.difficulty switch
            {
                PuzzleDifficulty.practice => TimeSpan.FromSeconds(50),
                PuzzleDifficulty.Medium => TimeSpan.FromMinutes(15),
                PuzzleDifficulty.Hard => TimeSpan.FromMinutes(35),
                PuzzleDifficulty.Expert => TimeSpan.FromMinutes(60)
            };
            if (stopwatch.Elapsed < minTime)
            {
                telemetery.didCheat= true;
            }
            return telemetery;                            
        }         
    }
}
