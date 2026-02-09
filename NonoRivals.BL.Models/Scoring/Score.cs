using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonoRivals.BL.Models.Scoring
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
