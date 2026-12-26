using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei.Affinities;

public class RepelAffinity:IAffinityEffect
{
    private readonly Unit _actualUnit;
    private readonly Unit _attackedUnit;
    private readonly IView _view;
    private Unit _damagedUnit;
    public int Priority { get; set; } = 1;

    public RepelAffinity(Unit actualUnit, Unit attackedUnit, IView view)
    {
        _actualUnit = actualUnit;
        _attackedUnit = attackedUnit;
        _view = view;
    }

    public void RespondToAttack(double baseDamage)
    {
        int finalDamage = (int) Math.Floor(baseDamage);
        _actualUnit.Stats.ActualHealthPoints -= finalDamage;
        _view.ShowRepelEffect(_actualUnit.Name, _attackedUnit.Name, finalDamage);
        _damagedUnit = _actualUnit;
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
        _damagedUnit = _actualUnit;
        _actualUnit.Stats.ActualHealthPoints = 0;
        _view.ShowHitRepelMessage(_actualUnit.Name, _attackedUnit.Name);
    }
}