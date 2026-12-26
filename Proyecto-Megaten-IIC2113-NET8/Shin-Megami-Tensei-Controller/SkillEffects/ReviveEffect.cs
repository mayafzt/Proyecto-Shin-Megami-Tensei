namespace Shin_Megami_Tensei.SkillEffects;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;

using Interfaces;
using Factories;

public class ReviveEffect : ISkillEffect
{
    private readonly Unit _actualUnit;
    private readonly Team _actualTeam;
    private readonly Skill _skill;
    private readonly IView _view;
    
    public ReviveEffect(Unit actualUnit, Team actualTeam, Skill skill, IView view)
    {
        _actualUnit = actualUnit;
        _actualTeam = actualTeam;
        _skill = skill;
        _view = view;
    }
    public void ApplyEffect()
    {
        ITargetSelector selector = TargetFactory.Create(_skill, _actualUnit, _actualTeam, 1, _view);
        Unit[] objectives = selector.GetDeathObjectives(_actualTeam);
        _actualUnit.Stats.ActualManaPoints -= _skill.Cost;
        ReviveUnits(objectives);
        ConsumeTurns(_actualTeam);
    }

    private void ReviveUnits(Unit[] objectives)
    {
        _view.ShowSeparator();
        foreach (Unit unit in objectives)
        {
            if (unit.Hits > 0) ReviveUnit(unit);
            unit.Hits = 0;
        }
    }

    private void ReviveUnit(Unit healedUnit)
    {
        int healing = GetHealingAmount(healedUnit);
        healedUnit.Stats.ActualHealthPoints += healing;
        if (healedUnit is Samurai) healedUnit.IsOnBoard = true;
        _view.ShowReviveMessage(_actualUnit.Name, healedUnit.Name, healing);
        _view.ShowHpMessage(healedUnit);
    }
    
    private int GetHealingAmount(Unit healedUnit)
    {
        if (_skill.Effect.Contains("half"))
            return (int) Math.Floor(0.5 * healedUnit.Stats.MaxHealthPoints);
        return (int) healedUnit.Stats.MaxHealthPoints;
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