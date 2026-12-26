using Shin_Megami_Tensei_GUI;
using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei_View.GUI;

public class GuiUnitAdapter : IUnit
{
    private readonly Unit _unit;

    public GuiUnitAdapter (Unit unit)
    {
        _unit = unit; 
    }
    
    public string Name   => _unit.Name;
    public int    HP     => _unit.Stats.ActualHealthPoints;
    public int    MP     => _unit.Stats.ActualManaPoints;
    public int    MaxHP  => _unit.Stats.MaxHealthPoints;
    public int    MaxMP  => _unit.Stats.MaxManaPoints;
}