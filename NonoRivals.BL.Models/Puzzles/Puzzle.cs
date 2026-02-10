using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.BL.Models.GameScreen
{
    public class Puzzle //Should have difficulty level, Completetion Status, Grid, Error Count, Current Score
    {
        public Guid Id { get; set; }
        public int CompletionStatus { get; set; }
        public int PuzzleErrors { get; set; }
        public int PuzzleScore { get; set; }
        public Grid Grid { get; set; }

        public enum Difficulty
        {
            Practice,
            Easy,
            Normal,
            Hard
        }
    }
}
