using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei.Affinities;

public class NullAffinity:IAffinityEffect
{
    private readonly Unit _actualUnit;
    private readonly Unit _attackedUnit;
    private readonly IView _view;
    private Unit _damagedUnit;
    
    public int Priority { get; set; } = 3;

    public NullAffinity(Unit actualUnit, Unit attackedUnit, IView view)
    {
        _actualUnit = actualUnit;
        _attackedUnit = attackedUnit;
        _view = view;
    }

    public void RespondToAttack(double baseDamage)
    {
        _view.ShowNullEffect(_actualUnit.Name, _attackedUnit.Name);
        _damagedUnit = _attackedUnit;
    }
    
    public void ConsumeTurns(Team team)
    {
        ConsumeOneTurn(team);
        ConsumeOneTurn(team);
    }

    private static void ConsumeOneTurn(Team team)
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
        _view.ShowNullEffect(_actualUnit.Name, _attackedUnit.Name);
    }
}