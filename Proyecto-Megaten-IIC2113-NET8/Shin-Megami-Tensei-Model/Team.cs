namespace Shin_Megami_Tensei_Model;

public class Team
{
    public readonly Samurai Samurai;
    private readonly Monster[] _monsters;
    public readonly Unit[] UnitsOnBoard = new Unit[4];
    public Queue<Unit> UnitsOrder; 
    
    public readonly int PlayerNumber;
    
    public int FullTurns;
    public int BlinkingTurns = 0;
    public int ObtainedBlinkingTurns = 0;
    
    public int UsedSkills = 0;
    public int UsedFullTurns = 0;
    public int UsedBlinkingTurns = 0;
    
    public Team(Samurai samurai,Monster[] monsters, int playerNumber)
    {
        Samurai = samurai;
        _monsters = monsters;
        PlayerNumber = playerNumber;
        SetUnitsOnBoard();
        UnitsOrder = GetBoardOrder();

    }

    private void SetUnitsOnBoard()
    {
        Samurai.IsOnBoard = true;
        UnitsOnBoard[0] = Samurai;
        Monster[] monstersOnBoard = _monsters.Take(3).ToArray();
        
        for (int i = 0; i < monstersOnBoard.Length; i++)
        {
            monstersOnBoard[i].IsOnBoard = true;
            UnitsOnBoard[i + 1] = monstersOnBoard[i];
        }
    }

    public Queue<Unit> GetBoardOrder()
    {
        Unit[] unitsAlive = UnitsOnBoard
            .Where(unit => unit != null)
            .ToArray();

        Unit[] orderedUnits = unitsAlive
            .OrderByDescending(unit => unit.Stats.AttackOrder)
            .ToArray();

        return new Queue<Unit>(orderedUnits);
    }



    public bool TheUnitsAreAlive()
    {
        long healthPoints = 0;
        
        foreach (Unit unit in UnitsOnBoard)
        {
            if (unit != null) healthPoints += unit.Stats.ActualHealthPoints;
        }
        return healthPoints > 0;
    }
    
    public Unit[] GetUnitsAlive()
    {
        return UnitsOnBoard
            .Where(unit => unit != null && unit.Stats.ActualHealthPoints > 0 && unit.IsOnBoard)
            .ToArray();
    }
    
    public Unit[] GetUnitsDeath()
    {
        Unit[] teamUnits = new Unit[_monsters.Length + 1];
        teamUnits[0] = Samurai;
        Array.Copy(_monsters, 0, teamUnits, 1, _monsters.Length);

        Unit[] unitsDeath = teamUnits
            .Where(unit => unit.Stats.ActualHealthPoints == 0)
            .ToArray();

        return unitsDeath;
    }


    public Unit[] FilterOrderUnitsAlive()
    {
        return UnitsOrder
            .Where(unit => unit.Stats.ActualHealthPoints > 0)
            .ToArray();
    }

    
    public Monster[] GetReservedMonsters()
    {
        return _monsters
            .Where(monster => !monster.IsOnBoard && monster.Stats.ActualHealthPoints > 0)
            .ToArray();
    }


    public Monster[] GetAllReservedMonsters()
    {
        return _monsters
            .Where(monster => !monster.IsOnBoard)
            .ToArray();
    }
    
    public Unit GetUnitFromQueue()
    {
        return UnitsOrder.Dequeue();
    }

    public Unit GetNextUnit()
    {
        return UnitsOrder.Peek();
    }

    public void AddUnitToQueue(Unit unit)
    {
        UnitsOrder.Enqueue(unit);
    }

    public Unit[] GetAllUnits()
    {
        Unit[] units = UnitsOnBoard
            .Where(unit => unit != null)
            .ToArray();

        Unit[] reservedUnits = (Unit[]) GetAllReservedMonsters();

        return units.Concat(reservedUnits).ToArray();
    }



    
    
    
    
    
}