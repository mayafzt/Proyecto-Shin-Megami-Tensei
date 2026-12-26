using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Controllers;
using Shin_Megami_Tensei.Utils;

namespace Shin_Megami_Tensei.Data;
using Shin_Megami_Tensei_Model;
using DataHandlers;

public class GameData
{
    private readonly Team _firstTeam;
    private readonly Team _secondTeam;

    public Team ActualTeam;
    public Team ReservedTeam;
    
    private readonly IView _view;
    
    public GameData(string path, IView view)
    {
        TeamData teamData = new TeamData(path);
        _view = view;
        
        _firstTeam = teamData.CreateFirstTeam();
        _secondTeam = teamData.CreateSecondTeam();
        
        ActualTeam = _firstTeam;
        ReservedTeam = _secondTeam;
    }

    public bool AreTheUnitsAlive()
    {
        return _firstTeam.TheUnitsAreAlive() && _secondTeam.TheUnitsAreAlive();
    }
    
    public void AdvanceRound()
    {
        (ActualTeam, ReservedTeam) = (ReservedTeam, ActualTeam);
    }

    public Unit PreviewNextUnit()
    {
        return ActualTeam.GetNextUnit();
    }

    public Unit GetNextUnitTurn()
    {
        return ActualTeam.GetUnitFromQueue();
    }

    public void PutActualUnitInQueue(Unit unit)
    {
        ActualTeam.AddUnitToQueue(unit);
    }
    
    public void UpdateBoard()
    {
        TeamController.UpdateTeam(ActualTeam);
        TeamController.UpdateTeam(ReservedTeam);
        
        TeamController.UpdateQueue(ActualTeam);
        TeamController.UpdateQueue(ReservedTeam);
    }

    public bool ThereAreTurnToPlay()
    {
        return ActualTeam.FullTurns + ActualTeam.BlinkingTurns > 0;
    }

    public void ShowGameInformation()
    {
        _view.ShowGameInformation(_firstTeam, _secondTeam);
        _view.ShowTurns(ActualTeam.FullTurns, ActualTeam.BlinkingTurns);
        Unit[] aliveUnits = ActualTeam.FilterOrderUnitsAlive();
        _view.ShowUnitsOrder(aliveUnits);
    }
    
    public Team GetWinnerTeam()
    {
        if (_firstTeam.TheUnitsAreAlive())
        {
            return _firstTeam;
        }
        return _secondTeam;
    }

    public void SetActualTurn()
    {
        _view.ShowActualTurn(ActualTeam.Samurai.Name, ActualTeam.PlayerNumber); 
        ActualTeam.UnitsOrder = ActualTeam.GetBoardOrder();
        ActualTeam.FullTurns = TurnManager.AssignTurns(ActualTeam.UnitsOrder);
    }

    public void EndUnitTurn()
    {
        _view.ShowUsedTurns(ActualTeam);
        TurnManager.ResetUsedTurns(ActualTeam);
    }
}