using Shin_Megami_Tensei_GUI;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View.GUI;

public class GuiStateBuilder
{
    private Team _team1;
    private Team _team2;
    private Unit[] _order;
    private int _fullTurns;
    private int _blinkingTurns;
    private IEnumerable<string> _options = Enumerable.Empty<string>();

    public void SetTeams(Team t1, Team t2)
    {
        _team1 = t1;
        _team2 = t2;
    }
    public void SetOrder(Unit[] order) 
        => _order = order;

    public void SetTurns(int full, int blinking)
    {
        _fullTurns = full;
        _blinkingTurns = blinking;
    }

    public void SetOptions(IEnumerable<string> options)
    {
        _options = options;
    }

    public IState Build()
    {
        return new GuiStateAdapter(
            _team1,
            _team2,
            _order,
            _fullTurns,
            _blinkingTurns,
            _options
        );
    }
}