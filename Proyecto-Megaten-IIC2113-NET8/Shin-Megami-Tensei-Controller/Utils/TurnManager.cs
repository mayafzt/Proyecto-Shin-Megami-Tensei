namespace Shin_Megami_Tensei.Utils;
using Shin_Megami_Tensei_Model;

public static class TurnManager
{
    public static int AssignTurns(Queue<Unit> unitsOrder)
    {
        int fullTurns = 0;
        Unit[] units = unitsOrder.ToArray();

        foreach (Unit unit in units)
        {
            if (unit.Stats.ActualHealthPoints > 0)
            {
                fullTurns++;
            }
        }

        return fullTurns;
    }
    
    public static void ResetUsedTurns(Team actualTeam)
    {
        actualTeam.UsedBlinkingTurns = 0;
        actualTeam.UsedFullTurns = 0;
        actualTeam.ObtainedBlinkingTurns = 0;
    }
}