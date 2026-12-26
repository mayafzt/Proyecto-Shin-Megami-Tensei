using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei.Controllers;

public class TeamController
{
    public static void ReplaceMonsterInQueue(Team team, int position, Monster monsterReserved)
    {
        Unit monsterOnBoard = team.UnitsOnBoard[position];
        
        List<Unit> unitsInQueue = new List<Unit>(team.UnitsOrder);
        int indexOnBoard = unitsInQueue.IndexOf(monsterOnBoard);
        
        if (indexOnBoard != -1) unitsInQueue[indexOnBoard] = monsterReserved;
        else unitsInQueue.Add(monsterReserved);
        team.UnitsOrder = new Queue<Unit>(unitsInQueue);
    }
    
    public static void ReplaceMonsterInBoard(Team team, int position, Monster monsterReserved)
    {
        Unit monsterOnBoard = team.UnitsOnBoard[position];
        
        if (monsterOnBoard is not null) monsterOnBoard.IsOnBoard = false;
        monsterReserved.IsOnBoard = true;

        team.UnitsOnBoard[position] = monsterReserved;
    }
    
    public static void UpdateTeam(Team team)
    {
        for(int i = 1; i < team.UnitsOnBoard.Length; i++)
        {
            if (team.UnitsOnBoard[i] != null && team.UnitsOnBoard[i].Stats.ActualHealthPoints == 0)
            {
                team.UnitsOnBoard[i].IsOnBoard = false;
                team.UnitsOnBoard[i] = null;
            }
        }
    }

    public static void UpdateQueue(Team team)
    {
        Unit[] unitsInQueue = team.UnitsOrder.ToArray();

        Unit[] filteredUnits = unitsInQueue
            .Where(unit => unit.IsOnBoard)
            .ToArray();

        team.UnitsOrder = new Queue<Unit>(filteredUnits);
    }

    
    
}