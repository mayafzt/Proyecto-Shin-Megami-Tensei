namespace Shin_Megami_Tensei.SkillEffects.SpecificSkills;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;

using Interfaces;
using Factories;

public class Recarmdra : ISkillEffect
{
    private readonly Unit _actualUnit;
    private readonly Team _actualTeam;
    private readonly Skill _skill;
    private readonly IView _view;
    
    public Recarmdra(Unit actualUnit, Team actualTeam, Skill skill, IView view)
    {
        _actualUnit = actualUnit;
        _actualTeam = actualTeam;
        _skill = skill;
        _view = view;
    }
    public void ApplyEffect()
    {
        Unit[] objectives = _actualTeam.GetAllUnits();
        _actualUnit.Stats.ActualHealthPoints = 0;
        _actualUnit.Stats.ActualManaPoints -= _skill.Cost;
        ReviveUnits(objectives);
        ConsumeTurns(_actualTeam);
    }

    private void ReviveUnits(Unit[] objectives)
    {
        _view.ShowSeparator();
        foreach (Unit unit in objectives)
        {
            if (unit!=_actualUnit) ReviveUnit(unit);
        }
        _view.ShowHpMessage(_actualUnit);
    }

    private void ReviveUnit(Unit healedUnit)
    {
        int healing = GetHealingAmount(healedUnit);
        if (healedUnit.Stats.ActualHealthPoints == 0)
            _view.ShowReviveMessage(_actualUnit.Name, healedUnit.Name, healing);
        else
            _view.ShowHealMessage(_actualUnit.Name, healedUnit.Name, healing);
        healedUnit.Stats.ActualHealthPoints += healing;
        if (healedUnit is Samurai) healedUnit.IsOnBoard = true;
        _view.ShowHpMessage(healedUnit);
    }
    
    private int GetHealingAmount(Unit healedUnit)
    {
        int baseHealing = (int)Math.Floor(0.5 * healedUnit.Stats.MaxHealthPoints);
        return baseHealing;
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