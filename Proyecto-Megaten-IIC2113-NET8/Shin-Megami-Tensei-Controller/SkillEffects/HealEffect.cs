using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei.Factories;

namespace Shin_Megami_Tensei.SkillEffects;

public class HealEffect : ISkillEffect
{
    private readonly Unit _actualUnit;
    private readonly Team _actualTeam;
    private readonly Skill _skill;
    
    private readonly IView _view;
    public HealEffect(Unit actualUnit, Team actualTeam, Skill skill, IView view)
    {
        _actualUnit = actualUnit;
        _actualTeam = actualTeam;
        _skill = skill;
        _view = view;
    }
    public void ApplyEffect()
    {
        ITargetSelector selector = TargetFactory.Create(_skill, _actualUnit, _actualTeam, 1, _view);
        Unit[] objectives = selector.GetAliveObjectives(_actualTeam);
        HealUnits(objectives);
        ConsumeTurns(_actualTeam);
        _actualUnit.Stats.ActualManaPoints -= _skill.Cost;
    }

    private void HealUnits(Unit[] units)
    {
        units = MoveActualUnitToTheEnd(units);
        _view.ShowSeparator();
        foreach (Unit unit in units)
        {
            if (unit.Hits > 0) HealUnit(unit);
            unit.Hits = 0;
        }
    }

    private Unit[] MoveActualUnitToTheEnd(Unit[] units)
    {
        if (units.Contains(_actualUnit))
        {
            units = units
                .Where(u => u != _actualUnit)
                .Append(_actualUnit)
                .ToArray();
        }
        return units;
    }

    private void HealUnit(Unit healedUnit)
    {
        int healing = (int) Math.Floor((double) _skill.Power / 100 * healedUnit.Stats.MaxHealthPoints);
        healedUnit.Stats.ActualHealthPoints += healing;
        _view.ShowHealMessage(_actualUnit.Name, healedUnit.Name, healing);
        _view.ShowHpMessage(healedUnit);
        healedUnit.Hits--;

    }
    private void ConsumeTurns(Team team)
    {
        if (team.BlinkingTurns > 0)
        {
            team.BlinkingTurns--;
            team.UsedBlinkingTurns++;
        }
        else if (team.FullTurns > 0)
        {
            team.FullTurns--;
            team.UsedFullTurns++;
        }
    }
}