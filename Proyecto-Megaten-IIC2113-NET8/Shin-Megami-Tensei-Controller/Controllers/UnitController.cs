using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei.Data.Dictionaries;

namespace Shin_Megami_Tensei.Controllers;

public static class UnitController
{
    public static void ResetPhysicalBuff(Unit unit)
    {
        unit.PhysicalBuff = 1;
    }

    public static void ResetMagicalBuff(Unit unit)
    {
        unit.MagicalBuff = 1;
    }
    
}