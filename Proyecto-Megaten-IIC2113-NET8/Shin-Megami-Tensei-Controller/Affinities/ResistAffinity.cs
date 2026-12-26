using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Data.Dictionaries;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei.Interfaces;

namespace Shin_Megami_Tensei.Affinities;


public class ResistAffinity:IAffinityEffect
{
    private readonly Unit _actualUnit;
    private readonly Unit _attackedUnit;
    private readonly IView _view;
    private Unit _damagedUnit;
    public int Priority { get; set; } = 7;

    public ResistAffinity(Unit actualUnit, Unit attackedUnit, IView view)
    {
        _actualUnit = actualUnit;
        _attackedUnit = attackedUnit;
        _view = view;
    }

    public void RespondToAttack(double baseDamage)
    {
        int finalDamage = CalculateFinalDamage(baseDamage);
        _attackedUnit.Stats.ActualHealthPoints -= finalDamage;
        _view.ShowResistantEffect(_actualUnit.Name, _attackedUnit.Name);
        _view.ShowDamageMessage(_attackedUnit.Name, finalDamage);
        _damagedUnit = _attackedUnit;
    }

    private int CalculateFinalDamage(double baseDamage)
    {
        double offensiveGrade = OffensiveGrades.GetOffensiveGrade(_actualUnit.OffensiveGrade);
        double defensiveGrade = DeffensiveGrades.GetDeffensiveGrade(_attackedUnit.DefensiveGrade);
        return (int) Math.Floor(baseDamage * 0.5 * offensiveGrade * defensiveGrade);
    }

    public void ConsumeTurns(Team team)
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
    public void ShowDamagedUnitHp()
    {
        _view.ShowHpMessage(_damagedUnit);
    }
    
    public void RespondToInstantKill(int skillPower)
    {
        _damagedUnit = _attackedUnit;
        bool theHitConditionIsMet = (_actualUnit.Stats.SkillEffectiveness + skillPower) >=
                            (2 * _attackedUnit.Stats.SkillEffectiveness);
        
        if (theHitConditionIsMet)
        {
            _view.ShowResistantEffect(_actualUnit.Name, _attackedUnit.Name);
            _attackedUnit.Stats.ActualHealthPoints = 0;
            _view.ShowHitMessage(_attackedUnit.Name);
        }
        else
        {
            _view.ShowMissMessage(_actualUnit.Name);
            Priority = 4;
        }
    }
}