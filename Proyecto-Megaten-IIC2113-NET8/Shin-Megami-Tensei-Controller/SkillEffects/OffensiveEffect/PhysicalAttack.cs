using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei.Controllers;
using Shin_Megami_Tensei.Data.Dictionaries;

namespace Shin_Megami_Tensei.SkillEffects.OffensiveEffect;


public class PhysicalAttack : MagicalAttack
{
    public PhysicalAttack(Unit actualUnit, Team actualTeam, Team reservedTeam, Skill skill, IView view)
        : base(actualUnit, actualTeam, reservedTeam, skill, view)
    {
        _actualUnit = actualUnit;
        _actualTeam = actualTeam;
        _reservedTeam = reservedTeam;
        _skill = skill;
        _view = view;
    }
    
    protected override double GetBaseDamage(Unit attackedUnit)
    {
        return Math.Sqrt((SelectStat(attackedUnit) * _skill.Power)) * _actualUnit.PhysicalBuff;   
    }

    protected override double SelectStat(Unit attackedUnit)
    {
        _view.ShowAttackMessage(_actualUnit.Name, attackedUnit.Name);
        return _actualUnit.Stats.PhysicalPower;
    }
    
    protected override void ResetUnitStats()
    {
        UnitController.ResetPhysicalBuff(_actualUnit);
    }
}