using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Controllers;
using Shin_Megami_Tensei.Data.Dictionaries;
using Shin_Megami_Tensei.Targets;

namespace Shin_Megami_Tensei.Actions;
using Interfaces;
using Factories;
using Shin_Megami_Tensei_Model;
using Utils;
public class ShootAction : IUnitAction
{
    private readonly Team _actualTeam;
    private readonly Team _reservedTeam;
    private readonly Unit _actualUnit;
    private readonly IView _view;
    private IAffinityEffect _affinity;

    public ShootAction(Team actualTeam, Team reservedTeam, Unit actualUnit, IView view)
    {
        _actualTeam = actualTeam;
        _reservedTeam = reservedTeam;
        _actualUnit = actualUnit;
        _view = view;
    }
    public void Execute()
    {
        ITargetSelector selector = new SingleTarget(_actualUnit, 0, _view);
        Unit unit = selector.GetAliveObjectives(_reservedTeam)[0];
        ShootUnit(unit);
        _affinity.ConsumeTurns(_actualTeam);
        _affinity.ShowDamagedUnitHp();
        _actualTeam.AddUnitToQueue(_actualUnit);
    }
    
    private void ShootUnit(Unit attackedUnit)
    {
        _view.ShowSeparator();
        _view.ShowShootMessage(_actualUnit.Name, attackedUnit.Name);
        
        string typeAffinity = attackedUnit.Affinity.GetAffinity("Gun");
        _affinity = AffinityFactory.Create(typeAffinity, _actualUnit, attackedUnit, _view);
        double baseDamage = _actualUnit.Stats.ShotPower * 80 * 0.0114  * _actualUnit.PhysicalBuff;
        _affinity.RespondToAttack(baseDamage);
        
        UnitController.ResetPhysicalBuff(_actualUnit);
    }
}