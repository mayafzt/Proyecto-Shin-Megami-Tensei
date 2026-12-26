using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei.Factories;
using Shin_Megami_Tensei.Utils;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei.Affinities;
using Shin_Megami_Tensei.Controllers;
using Shin_Megami_Tensei.Data.Dictionaries;
using Shin_Megami_Tensei.Data.Lists;

namespace Shin_Megami_Tensei.SkillEffects.OffensiveEffect;


public class MagicalAttack : ISkillEffect
{
    protected Unit _actualUnit;
    protected Team _actualTeam;
    protected Team _reservedTeam;
    protected Skill _skill;
    protected IView _view;
    
    protected AffinitiesList _usedAffinities = new AffinitiesList();
    protected DamageMessageManager _manager;
    
    public MagicalAttack(Unit actualUnit, Team actualTeam, Team reservedTeam, Skill skill, IView view)
    {
        _actualUnit = actualUnit;
        _actualTeam = actualTeam;
        _reservedTeam = reservedTeam;
        _skill = skill;
        _view = view;
    }
    public virtual void ApplyEffect()
    {
        int hits =  new Hits().CalculateHits(_skill.Hits, _actualTeam.UsedSkills);
        
        ITargetSelector selector = TargetFactory.Create(_skill, _actualUnit, _actualTeam, hits, _view);
        Unit[] objectives = selector.GetAliveObjectives(_reservedTeam);
        
        _manager = new DamageMessageManager(_skill, _actualUnit, objectives, _view);
        _actualUnit.Stats.ActualManaPoints -= _skill.Cost;
        AttackUnits(objectives);
        ConsumeTurns();
        
    }

    protected virtual void AttackUnits(Unit[] objectives)
    {
        _view.ShowSeparator();
        
        foreach (Unit unit in objectives)
        {
            if (unit.Hits > 0) AttackUnit(unit);
            unit.Hits = 0;
        }
    }
    
    protected virtual void AttackUnit(Unit unit)
    {
        string typeAffinity = unit.Affinity.GetAffinity(_skill.Type);
        IAffinityEffect affinity = AffinityFactory.Create(typeAffinity, _actualUnit, unit, _view);
        for (int i = 0; i < unit.Hits; i++)
        {
            double baseDamage = GetBaseDamage(unit);
            affinity.RespondToAttack(baseDamage);
            ResetUnitStats();
        }
        _manager.ShowDamagedUnit(affinity);
        _usedAffinities.AddAffinity(affinity);
    }
    
    protected virtual double GetBaseDamage(Unit attackedUnit)
    {
        return Math.Sqrt((SelectStat(attackedUnit) * _skill.Power)) * _actualUnit.MagicalBuff;   
    }
    
    protected virtual double SelectStat(Unit attackedUnit)
    {
        _view.ShowMagicMessage(_actualUnit.Name, attackedUnit.Name, 
            TypeAttacksDictionary.TranslateTypeAttack(_skill.Type));
        return _actualUnit.Stats.MagicPower;
    }
    
    protected virtual void ConsumeTurns()
    {
        var priorityEffect = _usedAffinities.GetPriorityAffinity();
        priorityEffect.ConsumeTurns(_actualTeam);
    }
    
    
    
    
    protected virtual void ResetUnitStats()
    {
        UnitController.ResetMagicalBuff(_actualUnit);
    }

    
    
    

}