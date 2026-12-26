using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei.SkillEffects.BuffEffects;


public class MagicalBuff : SupportEffect
{
    private readonly Unit _actualUnit;
    private readonly Team _actualTeam;
    private readonly Skill _skill;
    private readonly IView _view;
    
    public MagicalBuff(Unit actualUnit, Team actualTeam, Skill skill, IView view)
    {
        _actualUnit = actualUnit;
        _actualTeam = actualTeam;
        _skill = skill;
        _view = view;
    }

    public override void ApplyEffect()
    {
        _view.ShowSeparator();
        _actualUnit.MagicalBuff = 2.5;
        _actualUnit.Stats.ActualManaPoints -= _skill.Cost;
        ConsumeTurns(_actualTeam);
        _view.ShowMagicalBuffMessage(_actualUnit);
    }
}