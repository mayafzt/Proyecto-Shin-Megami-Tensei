using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Data.Dictionaries;

namespace Shin_Megami_Tensei.Affinities;

public class NeutralAffinity:IAffinityEffect
{
    private readonly Unit _actualUnit;
    private readonly Unit _attackedUnit;
    private readonly IView _view;
    private Unit _damagedUnit;
    
    public int Priority { get; set; } = 6;

    public NeutralAffinity(Unit actualUnit, Unit attackedUnit, IView view)
    {
        _actualUnit = actualUnit;
        _attackedUnit = attackedUnit;
        _view = view;
    }
    public void RespondToAttack(double baseDamage)
    {
        int finalDamage = CalculateFinalDamage(baseDamage);
        _attackedUnit.Stats.ActualHealthPoints -= finalDamage;
        _view.ShowDamageMessage(_attackedUnit.Name, finalDamage);
        _damagedUnit = _attackedUnit;
    }

    private int CalculateFinalDamage(double baseDamage)
    {
        double defensiveGrade = DeffensiveGrades.GetDeffensiveGrade(_attackedUnit.DefensiveGrade);
        double offensiveGrade = OffensiveGrades.GetOffensiveGrade(_actualUnit.OffensiveGrade);
        return (int) Math.Floor(baseDamage * offensiveGrade * defensiveGrade);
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
        bool theHitConditionIsMet =
            _actualUnit.Stats.SkillEffectiveness + skillPower >= _attackedUnit.Stats.SkillEffectiveness;
        
        if (theHitConditionIsMet)
        {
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