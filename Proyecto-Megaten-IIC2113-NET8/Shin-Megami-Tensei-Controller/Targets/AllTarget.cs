namespace Shin_Megami_Tensei.Targets;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;
using Interfaces;
using Exceptions;


public class AllTarget :ITargetSelector
{
    private readonly int _hits;

    public AllTarget(int hits)
    {
        _hits = hits;
    }
    public Unit[] GetAliveObjectives(Team team)
    {
        Unit[] units = team.GetUnitsAlive();
        foreach (Unit unit in units)
        {
            unit.Hits = _hits;
        }
        return units;
    }

    public Unit[] GetDeathObjectives(Team team)
    {
        Unit[] units = team.GetUnitsDeath();
        foreach (Unit unit in units)
        {
            unit.Hits = _hits;
        }
        return units;
    }
}