namespace NonoRivals.BL.Models.Puzzles
{
    public class Score
    {
        BaseWeight weight = BaseWeight.Easy;
        double Errors; //Amount of Errors
        //double BW = weight; //Base Weight        
    }
    public enum BaseWeight
    {
        Practice = 10,
        Easy = 60, 
        Medium = 180,
        Hard = 450 
    }
}
