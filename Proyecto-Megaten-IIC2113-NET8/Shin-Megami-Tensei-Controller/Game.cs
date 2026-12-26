using Shin_Megami_Tensei_GUI;
using Shin_Megami_Tensei_View.ConsoleLib;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei.Exceptions;
using Shin_Megami_Tensei.Data;
using Shin_Megami_Tensei.Factories;
using Shin_Megami_Tensei.Interfaces;

namespace Shin_Megami_Tensei;

public class Game
{
    private readonly string _teamsFolder;
    private readonly IView _view;
    
    private GameData _data;
    private Team _winner;
    
    public Game(View view, string teamsFolder)
    {
        _teamsFolder = teamsFolder;
        _view = new ConsoleGameView(view);
    }
    
    public Game(SMTGUI view, string teamsFolder)
    {
        _teamsFolder = teamsFolder;
        _view = new GuiGameView(view);
    }
    
    public void Play()
    {
        string file = _view.SelectTeamFile(_teamsFolder);
        if (TheTeamFileIsValid(file))
            StartGame();
    }

    private bool TheTeamFileIsValid(string file)
    {
        try
        {
            string teamFilePath = Path.Combine(_teamsFolder, file);
            _data = new GameData(teamFilePath, _view);
            return true;
        }
        catch (InvalidTeamException invalidTeam)
        {
            _view.ShowInvalidTeamMessage(invalidTeam.Message);
            return false;
        }
    }

    private void StartGame()
    {
        try
        {
            ExecuteTurns();
        }
        catch (GameEndException surrender)
        {
            _winner = surrender.Winner;
            _view.ShowGiveUpMessage(surrender.Looser.Samurai.Name, surrender.Looser.PlayerNumber);
        }
        _view.ShowWinner(_winner.Samurai.Name, _winner.PlayerNumber);
    }


    private void ExecuteTurns()
    {
        while (_data.AreTheUnitsAlive())
        {
            StartPlayerTurn();
            _data.AdvanceRound();
            _winner = _data.GetWinnerTeam();
        }
    }

    private void StartPlayerTurn()
    {
        _data.SetActualTurn();
        
        while (_data.ThereAreTurnToPlay() && _data.AreTheUnitsAlive())
        {
            StartTurn();
        }
    }


    private void StartTurn()
    {
        Unit actualUnit =  _data.PreviewNextUnit();

        if (actualUnit.Stats.ActualHealthPoints > 0)
        {
            _data.ShowGameInformation();
            actualUnit = _data.GetNextUnitTurn();
            ChooseAnAction(actualUnit);
        }
        else
        {
            _data.GetNextUnitTurn();
            _data.PutActualUnitInQueue(actualUnit);
        }
    }
    
    private void ChooseAnAction(Unit actualUnit)
    {
        bool theUserSelectedAnOption = false;
        
        while (!theUserSelectedAnOption)
        {
            int option = _view.SelectUnitOption(actualUnit);
            theUserSelectedAnOption = TheUserSelectedAnOption(actualUnit, option);
        } 
        _data.EndUnitTurn();
        _data.UpdateBoard();
    }
    
    private bool TheUserSelectedAnOption(Unit actualUnit, int userOption)
    {
        string firstOption = actualUnit.GetOptionSelected(userOption);
        IUnitAction option = OptionFactory.Create(firstOption, _data.ActualTeam, 
            _data.ReservedTeam, actualUnit, _view);
        try
        {
            option.Execute();
            return true;
        }
        catch (CancelOptionException)
        {
            return false;
        }
    }
    
}