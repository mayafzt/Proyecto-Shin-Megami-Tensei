using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei.SkillEffects.SpecificSkills;

public class BloodRitual : SupportEffect
{
    private readonly Unit _actualUnit;
    private readonly Team _actualTeam;
    private readonly Skill _skill;
    private readonly IView _view;
    
    public BloodRitual(Unit actualUnit, Team actualTeam, Skill skill, IView view)
    {
        _actualUnit = actualUnit;
        _actualTeam = actualTeam;
        _skill = skill;
        _view = view;
    }
    public override void ApplyEffect()
    {
        _actualUnit.OffensiveGrade++;
        _actualUnit.DefensiveGrade++;
        _actualUnit.Stats.ActualHealthPoints = 1;
        _actualUnit.Stats.ActualManaPoints -= _skill.Cost;
        ShowApplicationMessages();
        ConsumeTurns(_actualTeam);
    }

    private void ShowApplicationMessages()
    {
        _view.ShowSeparator();
        _view.ShowAttackBuffMessage(_actualUnit);
        _view.ShowDeffenseBuffMessage(_actualUnit);
        _view.ShowHpMessage(_actualUnit);
    }
}