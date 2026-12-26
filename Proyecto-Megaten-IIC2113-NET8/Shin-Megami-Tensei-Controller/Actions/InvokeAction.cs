using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei.Utils;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Controllers;

namespace Shin_Megami_Tensei.Actions;

public class InvokeAction :IUnitAction
{
    private readonly Team _actualTeam;
    private readonly Unit _actualUnit;
    private readonly IView _view;

    public InvokeAction(Team actualTeam, Unit actualUnit, IView view)
    {
        _actualTeam = actualTeam;
        _actualUnit = actualUnit;
        _view = view;
    }
    public void Execute()
    {
        Monster[] monsters = _actualTeam.GetReservedMonsters();
        Monster monster = InvokeManager.InvokeMonster(monsters, _view);
        InvokeMonster(monster);
        _view.ShowInvokeMessage(monster.Name);
        ConsumeTurns();
    }

    private void InvokeMonster(Monster monsterReserved)
    {
        if (_actualUnit is Samurai)
        {
            HandleSamuraiInvocation(monsterReserved);
        }
        else if (_actualUnit is Monster)
        {
            HandleMonsterInvocation(monsterReserved);
        }
    }
    
    private void HandleSamuraiInvocation(Monster monsterReserved)
    {
        int invokePosition = InvokeManager.SelectPosition(_view, _actualTeam);
        TeamController.ReplaceMonsterInQueue(_actualTeam, invokePosition, monsterReserved);
        TeamController.ReplaceMonsterInBoard(_actualTeam, invokePosition, monsterReserved);
        _actualTeam.AddUnitToQueue(_actualUnit);
    }

    private void HandleMonsterInvocation(Monster monsterReserved)
    {
        int index = Array.IndexOf(_actualTeam.UnitsOnBoard, (Monster)_actualUnit);
        
        TeamController.ReplaceMonsterInBoard(_actualTeam, index,monsterReserved);
        _actualTeam.AddUnitToQueue(monsterReserved);
    }
    private void ConsumeTurns()
    {
        if (_actualTeam.BlinkingTurns > 0)
        {
            _actualTeam.BlinkingTurns--;
            _actualTeam.UsedBlinkingTurns++;
        }
        else if (_actualTeam.FullTurns > 0)
        {
            _actualTeam.FullTurns--;
            _actualTeam.BlinkingTurns++;
            _actualTeam.ObtainedBlinkingTurns++;
            _actualTeam.UsedFullTurns++;
        }
    }
}