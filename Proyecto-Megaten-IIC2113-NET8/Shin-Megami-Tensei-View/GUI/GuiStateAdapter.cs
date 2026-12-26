using Shin_Megami_Tensei_GUI;
using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei_View.GUI;

public class GuiStateAdapter : IState
{
    public IPlayer Player1 { get; }
    public IPlayer Player2 { get; }
    public IEnumerable<string> Options { get; }
    public int Turns { get; }
    public int BlinkingTurns { get; }
    public IEnumerable<string> Order { get; }

    public GuiStateAdapter(Team team1, Team team2, Unit[] unitsOrder, int fullTurns, int blinkingTurns, IEnumerable<string> options)
    {
        Player1 = new GuiTeamAdapter(team1);
        Player2 = new GuiTeamAdapter(team2);
        Turns = fullTurns;
        BlinkingTurns = blinkingTurns;
        Options = options;

        Order = unitsOrder
            .Select(unit => unit.Name);
    }
}