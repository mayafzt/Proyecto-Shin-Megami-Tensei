using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei.SkillEffects.SpecificSkills;

public class BadCompany : InvocationEffect
{
    private readonly Unit _actualUnit;
    private readonly Team _actualTeam;
    private readonly Monster[] _monsters;
    private readonly Skill _skill;
    private readonly IView _view;
    
    public BadCompany(Unit actualUnit, Team actualTeam, Monster[] monsters, Skill skill, IView view) :
        base(actualUnit, actualTeam, monsters, skill, view)
    {
        _actualUnit = actualUnit;
        _actualTeam = actualTeam;
        _monsters = monsters;
        _skill = skill;
        _view = view;
    }
    public override void ApplyEffect()
    {
        var monster = _monsters.OrderByDescending(m => m.Stats.PhysicalPower).FirstOrDefault();
        InvokeMonster(monster);
        _actualUnit.Stats.ActualManaPoints -= _skill.Cost;
        ConsumeTurns(_actualTeam);
    }

}