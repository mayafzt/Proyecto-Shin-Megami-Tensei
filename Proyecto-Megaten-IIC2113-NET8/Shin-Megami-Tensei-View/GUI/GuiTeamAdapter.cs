using Shin_Megami_Tensei_GUI;
using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei_View.GUI;

public class GuiTeamAdapter :IPlayer
{
    private readonly Team _team;
    public GuiTeamAdapter(Team team)
    {
        _team = team;
    }
    
    public IUnit?[] UnitsInBoard 
        => _team.UnitsOnBoard
            .Select(unit => unit != null ? new GuiUnitAdapter(unit) : null)
            .ToArray();
    
    public IEnumerable<IUnit> UnitsInReserve 
        => _team.GetReservedMonsters()
            .Select(monster => new GuiUnitAdapter(monster));
}