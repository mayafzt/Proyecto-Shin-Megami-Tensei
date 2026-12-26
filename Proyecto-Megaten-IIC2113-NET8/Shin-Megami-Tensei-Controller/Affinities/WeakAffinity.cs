using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Data.Dictionaries;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei.Interfaces;

namespace Shin_Megami_Tensei.Affinities;


public class WeakAffinity:IAffinityEffect
{
    private readonly Unit _actualUnit;
    private readonly Unit _attackedUnit;
    private readonly IView _view;
    private Unit _damagedUnit;
    public int Priority { get; set; } = 5;

    public WeakAffinity(Unit actualUnit, Unit attackedUnit, IView view)
    {
        _actualUnit = actualUnit;
        _attackedUnit = attackedUnit;
        _view = view;
    }

    public void RespondToAttack(double baseDamage)
    {
        int finalDamage = CalculateFinalDamage(baseDamage);
        _attackedUnit.Stats.ActualHealthPoints -= finalDamage;
        _view.ShowWeakEffect(_actualUnit.Name, _attackedUnit.Name);
        _view.ShowDamageMessage(_attackedUnit.Name, finalDamage);
        _damagedUnit = _attackedUnit;
    }

    private int CalculateFinalDamage(double baseDamage)
    {
        double offensiveGrade = OffensiveGrades.GetOffensiveGrade(_actualUnit.OffensiveGrade);
        double defensiveGrade = DeffensiveGrades.GetDeffensiveGrade(_attackedUnit.DefensiveGrade);
        return (int) Math.Floor(baseDamage * 1.5 * offensiveGrade * defensiveGrade);
    }

    public void ConsumeTurns(Team team)
    {
        if (team.FullTurns > 0)
        {
            team.FullTurns--;
            team.BlinkingTurns++;
            team.ObtainedBlinkingTurns++;
            team.UsedFullTurns++;
        }
        else if (team.BlinkingTurns > 0)
        {
            team.BlinkingTurns--;
            team.UsedBlinkingTurns++;
        }
    }
    public void ShowDamagedUnitHp()
    {
        _view.ShowHpMessage(_damagedUnit);
    }
    
    public void RespondToInstantKill(int skillPower)
    {
        _view.ShowWeakEffect(_actualUnit.Name, _attackedUnit.Name);
        _damagedUnit = _attackedUnit;
        _attackedUnit.Stats.ActualHealthPoints = 0;
        _view.ShowHitMessage(_attackedUnit.Name);
    }
}