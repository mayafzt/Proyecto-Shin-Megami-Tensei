namespace Shin_Megami_Tensei.Actions;
using Shin_Megami_Tensei_Model;
using Interfaces;

public class PassTurnAction:IUnitAction
{
    private readonly Team _actualTeam;
    private readonly Unit _actualUnit;

    public PassTurnAction(Team actualTeam,Unit actualUnit)
    {
        _actualTeam = actualTeam;
        _actualUnit = actualUnit;
    }
    public void Execute()
    {
        ConsumeTurns();
        _actualTeam.AddUnitToQueue(_actualUnit);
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