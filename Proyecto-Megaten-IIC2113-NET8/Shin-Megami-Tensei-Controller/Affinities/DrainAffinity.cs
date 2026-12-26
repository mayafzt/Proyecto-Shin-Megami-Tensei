using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei.Affinities;

public class DrainAffinity : IAffinityEffect
{
    private readonly Unit _attackedUnit;
    private Unit _damagedUnit;
    private readonly IView _view;
    public int Priority { get; set; } = 2;


    public DrainAffinity(Unit attackedUnit, IView view)
    {
        _attackedUnit = attackedUnit;
        _view = view;
    }

    public void RespondToAttack(double baseDamage)
    {
        int finalDamage = (int) Math.Floor(baseDamage);
        _attackedUnit.Stats.ActualHealthPoints += finalDamage;
        _view.ShowDrainEffect(_attackedUnit.Name, finalDamage);
        _damagedUnit = _attackedUnit;
    }
    
    public void ConsumeTurns(Team team)
    {
        team.UsedBlinkingTurns += team.BlinkingTurns;
        team.UsedFullTurns += team.FullTurns;
        team.BlinkingTurns = 0;
        team.FullTurns = 0;
    }

    public void ShowDamagedUnitHp()
    {
        _view.ShowHpMessage(_damagedUnit);
    }

    public void RespondToInstantKill(int skillPower)
    {
        _damagedUnit = _attackedUnit;
    }
}