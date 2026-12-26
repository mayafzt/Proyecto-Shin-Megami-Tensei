using Shin_Megami_Tensei.Factories;
using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Exceptions;
using Shin_Megami_Tensei.Utils;

namespace Shin_Megami_Tensei.Actions;

public class UseSkillAction : IUnitAction
{
    private readonly Team _actualTeam;
    private readonly Team _reservedTeam;
    private readonly Unit _actualUnit;
    private readonly IView _view;

    public UseSkillAction(Team actualTeam, Team reservedTeam, Unit actualUnit, IView view)
    {
        _actualTeam = actualTeam;
        _reservedTeam = reservedTeam;
        _actualUnit = actualUnit;
        _view = view;
    }

    public void Execute()
    {
        Skill skill = SelectSkill();
        ISkillEffect effect = SkillEffectFactory.Create(skill, _actualUnit, _actualTeam, _reservedTeam, _view);
        effect.ApplyEffect();
        _actualTeam.AddUnitToQueue(_actualUnit);
        _actualTeam.UsedSkills++;
    }
    
    private Skill SelectSkill()
    {
        Skill[] availableSkills = _actualUnit.GetAvailableSkills();
        int skillOption = _view.SelectSkillOption(_actualUnit, availableSkills);
        
        if (skillOption == availableSkills.Length + 1)
        {
            throw new CancelOptionException("");
        }
        return availableSkills[skillOption - 1];
    }
}