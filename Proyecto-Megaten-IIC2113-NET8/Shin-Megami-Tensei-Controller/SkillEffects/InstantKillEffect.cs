using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei.Factories;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Data.Dictionaries;
using Shin_Megami_Tensei.Data.Lists;

namespace Shin_Megami_Tensei.SkillEffects;

public class InstantKillEffect : ISkillEffect
{
    private readonly Unit _actualUnit;
    private readonly Team _actualTeam;
    private readonly Team _reservedTeam;
    private readonly Skill _skill;
    private AffinitiesList _usedAffinities = new AffinitiesList(); 
    
    private readonly IView _view;
    public InstantKillEffect(Unit actualUnit, Team actualTeam, Team reservedTeam, Skill skill, IView view)
    {
        _actualUnit = actualUnit;
        _actualTeam = actualTeam;
        _reservedTeam = reservedTeam;
        _skill = skill;
        _view = view;
    }
    public void ApplyEffect()
    {
        ITargetSelector selector = TargetFactory.Create(_skill, _actualUnit, _actualTeam,1, _view);
        Unit[] objectives = selector.GetAliveObjectives(_reservedTeam);
        KillUnits(objectives);
    }

    private void KillUnits(Unit[] objectives)
    {
        _view.ShowSeparator();
        foreach (Unit unit in objectives)
        {
            if (unit.Hits > 0) KillUnit(unit);
            unit.Hits = 0;
        }
        _actualUnit.Stats.ActualManaPoints -= _skill.Cost;
        ConsumeTurns();
    }

    private void KillUnit(Unit attackedUnit)
    {
        string typeAffinity = attackedUnit.Affinity.GetAffinity(_skill.Type);
        IAffinityEffect affinity = AffinityFactory.Create(typeAffinity, _actualUnit, attackedUnit, _view);
        string typeAttack = TypeAttacksDictionary.TranslateTypeAttack(_skill.Type);
        _view.ShowLightOrDarkAttackMessage(_actualUnit.Name, attackedUnit.Name, typeAttack);
        affinity.RespondToInstantKill(_skill.Power);
        affinity.ShowDamagedUnitHp();
        _usedAffinities.AddAffinity(affinity);
    }
    
    private void ConsumeTurns()
    {
        var priorityEffect = _usedAffinities.GetPriorityAffinity();
        priorityEffect.ConsumeTurns(_actualTeam);
    }

}