using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei.Exceptions;

namespace Shin_Megami_Tensei.Targets;

public class SingleTarget : ITargetSelector
{
    private readonly Unit _actualUnit;
    private readonly int _hits;
    private readonly IView _view;

    public SingleTarget(Unit actualUnit, int hits, IView view)
    {
        _actualUnit = actualUnit;
        _hits = hits;
        _view = view;
    }
    public Unit[] GetAliveObjectives(Team reservedTeam)
    {
        Unit[] objectives = reservedTeam.GetUnitsAlive();
        return SelectObjective(objectives);
    }

    public Unit[] GetDeathObjectives(Team reservedTeam)
    {
        Unit[] objectives = reservedTeam.GetUnitsDeath();
        return SelectObjective(objectives);
    }

    private Unit[] SelectObjective(Unit[] objectives)
    {
        int attackOption = _view.SelectAttackOption(_actualUnit.Name, objectives);
        
        if (attackOption == objectives.Length + 1)
            throw new CancelOptionException("");
        
        Unit objective = objectives[attackOption - 1];
        objective.Hits = _hits;
        return [objective];
    }
}