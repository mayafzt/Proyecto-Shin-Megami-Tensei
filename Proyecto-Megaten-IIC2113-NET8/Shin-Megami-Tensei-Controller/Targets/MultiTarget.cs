using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei.Targets;

public class MultiTarget : ITargetSelector
{
    private Team _team;
    private int _hits;

    public MultiTarget(Team team, int hits)
    {
        _team = team;
        _hits = hits;
    }
    public Unit[] GetAliveObjectives(Team team)
    {
        Unit[] aliveUnits = team.GetUnitsAlive();
        int numberOfAliveUnits = aliveUnits.Length;
        int i = _team.UsedSkills % numberOfAliveUnits;

        bool itsEven = (i % 2 == 0);
        int index = i;
        
        for (int j = 0; j < _hits; j++)
        {
            aliveUnits[index].Hits++;
            if (itsEven)
                index = (index + 1 + numberOfAliveUnits) % numberOfAliveUnits;
            else
                index = (index - 1 + numberOfAliveUnits) % numberOfAliveUnits;
        }

        return aliveUnits;
    }

    public Unit[] GetDeathObjectives(Team team)
    {
        return team.GetUnitsDeath();
    }

}