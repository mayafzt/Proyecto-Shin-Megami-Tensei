using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei.SkillEffects.OffensiveEffect;


public class AlmightAttack : MagicalAttack
{
    private int _units;
    public AlmightAttack(Unit actualUnit, Team actualTeam, Team reservedTeam, Skill skill, IView view)
        : base(actualUnit, actualTeam, reservedTeam, skill, view)
    {
        _actualUnit = actualUnit;
        _actualTeam = actualTeam;
        _reservedTeam = reservedTeam;
        _skill = skill;
        _view = view;
    }

    protected override void AttackUnits(Unit[] objectives)
    {
        _units = objectives.Length;
        base.AttackUnits(objectives);
    }
    
    protected override void AttackUnit(Unit unit)
    {
        for (int i = 0; i < unit.Hits; i++)
        {
            int finalDamage = CalculateFinalDamage(unit);
            DrainStat(unit, finalDamage);
            unit.Hits--;
        }
        _units--;
    }
    
    private int CalculateFinalDamage(Unit attackedUnit)
    {
        double baseDamage = Math.Sqrt((SelectStat(attackedUnit) * _skill.Power)) * _actualUnit.MagicalBuff;
        ResetUnitStats();
        return (int) Math.Floor(baseDamage);
    }

    private void DrainStat(Unit unit, int baseDamage)
    {
        if (_skill.Effect.Contains("HP", StringComparison.OrdinalIgnoreCase))
        {
            DrainHp(unit, baseDamage);
        }
        if (_skill.Effect.Contains("MP", StringComparison.OrdinalIgnoreCase))
        {
            DrainMp(unit, baseDamage);
        }
    }

    private void DrainHp(Unit unit, int baseDamage)
    {
        int healingAmount = Math.Min(baseDamage, unit.Stats.ActualHealthPoints);
        _actualUnit.Stats.ActualHealthPoints += healingAmount;
        unit.Stats.ActualHealthPoints -= healingAmount;
        _view.ShowDrainHpMessage(unit, healingAmount);
        _view.ShowHpMessage(unit);
        if (_units == 1)
            _view.ShowHpMessage(_actualUnit);
    }

    private void DrainMp(Unit unit, int baseDamage)
    {
        int mpAmount = Math.Min(baseDamage, unit.Stats.ActualManaPoints);
        _actualUnit.Stats.ActualManaPoints += mpAmount;
        unit.Stats.ActualManaPoints -= mpAmount;
        _view.ShowDrainMpMessage(unit, mpAmount);
        _view.ShowMpMessage(unit);
        if (_units == 1)
            _view.ShowMpMessage(_actualUnit);
        
    }
    
    protected override void ConsumeTurns()
    {
        if (_actualTeam.BlinkingTurns > 0)
        {
            _actualTeam.BlinkingTurns--;
            _actualTeam.UsedBlinkingTurns++;
        }
        else if (_actualTeam.FullTurns > 0)
        {
            _actualTeam.FullTurns--;
            _actualTeam.UsedFullTurns++;
        }
    }
}