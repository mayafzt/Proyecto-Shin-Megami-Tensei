namespace Shin_Megami_Tensei.Data.Dictionaries;

public class DeffensiveGrades
{
    private static Dictionary<int, double> _multipliers = new ()
    {
        { -3, 1.75 },
        { -2, 1.5 },
        {-1 , 1.25},
        { 0 , 1},
        {1, 0.875},
        {2, 0.75},
        {3, 0.625}
    };
        
    public static double GetDeffensiveGrade(int grade)
    {
        return _multipliers[grade];
    }
}