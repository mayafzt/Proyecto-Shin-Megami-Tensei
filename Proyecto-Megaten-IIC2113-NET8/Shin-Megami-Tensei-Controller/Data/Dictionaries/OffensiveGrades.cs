namespace Shin_Megami_Tensei.Data.Dictionaries;

public class OffensiveGrades
{
    private static Dictionary<int, double> _multipliers = new ()
    {
        { -3, 0.625 },
        { -2, 0.75 },
        {-1 , 0.875},
        { 0 , 1},
        {1, 1.25},
        {2, 1.5},
        {3, 1.75}
    };
        
    public static double GetOffensiveGrade(int grade)
    {
        return _multipliers[grade];
    }
}