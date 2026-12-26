namespace Shin_Megami_Tensei.Actions;
using Exceptions;
using Interfaces;

public class NullAction : IUnitAction
{
    public void Execute()
    {
        throw new CancelOptionException("");
    }
}