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
            {// TODO: adjust sec to real end times
                PuzzleDifficulty.practice => TimeSpan.FromSeconds(40),
                PuzzleDifficulty.Medium => TimeSpan.FromMinutes(4),
                PuzzleDifficulty.Hard => TimeSpan.FromMinutes(10),
                PuzzleDifficulty.Expert => TimeSpan.FromMinutes(25)
            };
            if (stopwatch.Elapsed < minTime)
            {
                telemetery.didCheat= true;
            }
            return telemetery;
                            
        }
        
       public void addError()
        {
            telemetery.errorCount++;
        }
        
        
    }
}
