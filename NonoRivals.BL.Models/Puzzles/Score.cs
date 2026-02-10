namespace NonoRivals.BL.Models.Puzzles
{
    public class Score
    {
        static BaseWeight weight = new BaseWeight();
        double Errors; //Amount of Errors
        static double BW = (double)weight; //Base Weight
        double PenaltyWeight() { return Math.Exp(-(Errors * Errors) * BW / 109.0); }
    }
    
    public enum BaseWeight
    {
        Practice = 10,
        Easy = 60, 
        Medium = 180,
        Hard = 450 
    }
}
