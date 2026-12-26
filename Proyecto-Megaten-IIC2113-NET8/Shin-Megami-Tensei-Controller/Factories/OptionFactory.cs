using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei.Actions;
using Shin_Megami_Tensei.Exceptions;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei.Factories;

public static class OptionFactory
{
    public static IUnitAction Create(
        string option,
        Team actualTeam,
        Team reservedTeam,
        Unit actualUnit,
        IView view)
    {
        return option switch
        {
            "Atacar" => new AttackAction(actualTeam, reservedTeam, actualUnit, view),
            "Disparar" => new ShootAction(actualTeam, reservedTeam, actualUnit, view),
            "Usar Habilidad" => new UseSkillAction(actualTeam, reservedTeam, actualUnit, view),
            "Invocar" => new InvokeAction(actualTeam, actualUnit, view),
            "Pasar Turno" => new PassTurnAction(actualTeam, actualUnit),
            "Rendirse" => throw new GameEndException(reservedTeam, actualTeam),
            _ => new NullAction()
        };
    }
}