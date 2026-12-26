using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei.Utils;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Controllers;

namespace Shin_Megami_Tensei.SkillEffects;

public class InvocationEffect : ISkillEffect
{
    private readonly Unit _actualUnit;
    private readonly Team _actualTeam;
    private readonly Monster[] _monsters;
    private readonly Skill _skill;
    private readonly IView _view;
    
    public InvocationEffect(Unit actualUnit, Team actualTeam, Monster[] monsters, Skill skill, IView view)
    {
        _actualUnit = actualUnit;
        _actualTeam = actualTeam;
        _monsters = monsters;
        _skill = skill;
        _view = view;
    }
    public virtual void ApplyEffect()
    {
        var monster = InvokeManager.InvokeMonster(_monsters, _view);
        InvokeMonster(monster);
        _actualUnit.Stats.ActualManaPoints -= _skill.Cost;
        ConsumeTurns(_actualTeam);
    }

    protected void InvokeMonster(Monster monsterReserved)
    {
        int invokePosition = InvokeManager.SelectPosition(_view, _actualTeam);
        _view.ShowInvokeMessage(monsterReserved.Name);
        if (monsterReserved.Stats.ActualHealthPoints == 0)
        {
            monsterReserved.Stats.ActualHealthPoints = monsterReserved.Stats.MaxHealthPoints;
            _view.ShowReviveMessage(
                _actualUnit.Name, 
                monsterReserved.Name, 
                monsterReserved.Stats.MaxHealthPoints);
            _view.ShowHpMessage(monsterReserved);
        }
        ReplaceMonster(invokePosition, monsterReserved);
}
    private void ReplaceMonster(int invokePosition, Monster monsterReserved)
    {
        TeamController.ReplaceMonsterInQueue(_actualTeam, invokePosition, monsterReserved);
        TeamController.ReplaceMonsterInBoard(_actualTeam, invokePosition, monsterReserved);
    }
    
    protected void ConsumeTurns(Team team)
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
}