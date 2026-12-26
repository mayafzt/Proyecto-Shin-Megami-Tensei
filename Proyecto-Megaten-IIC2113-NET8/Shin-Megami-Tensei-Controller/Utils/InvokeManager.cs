using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Exceptions;
using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei.Utils;


public static class InvokeManager
{
    public static int SelectPosition(IView view, Team actualTeam)
    {
        int invokePosition = view.SelectPositionToInvoke(actualTeam.UnitsOnBoard);
        
        if (invokePosition == 4)  throw new CancelOptionException("");
        
        return invokePosition;
    }
    
    public static Monster InvokeMonster(Monster[] objectives, IView view)
    {
        int attackOption = view.SelectInvokeOption(objectives);
        
        if (attackOption == objectives.Length + 1) throw new CancelOptionException("");
        
        return objectives[attackOption-1];
    }
}