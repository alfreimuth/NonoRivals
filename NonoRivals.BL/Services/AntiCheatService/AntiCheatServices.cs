using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.BL.Services.AntiCheatServices
{
    public class AntiCheatServices
    {
        public int puzzleId (get; set;)
        public int errorCount(get;set;)
        public datetime startTime(get;set;)
        public datetime endTime (get;set;)
        public bool didCheat(get;set;)=false
        // method for endtime
    }
}
