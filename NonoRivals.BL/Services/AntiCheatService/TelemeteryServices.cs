using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.BL.Services.AntiCheatServices
{
    public class TelemeteryServices
    {
        public enum PuzzleDifficulty
        {// maybe name changes
            practice = 1,
            Medium = 2,
            Hard = 3,
            Expert = 4
        }
        public int puzzleId { get; set; }
        public int errorCount { get; set; }
        public PuzzleDifficulty difficulty { get; set; }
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
