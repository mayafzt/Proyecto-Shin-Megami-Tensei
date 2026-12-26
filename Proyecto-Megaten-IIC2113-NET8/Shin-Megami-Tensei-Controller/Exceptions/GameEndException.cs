using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei.Exceptions;

public class GameEndException : Exception
{
    public Team Winner { get; }
    public Team Looser { get; }

    public GameEndException(Team winner, Team looser)
    {
        Winner = winner;
        Looser = looser;
    }

}