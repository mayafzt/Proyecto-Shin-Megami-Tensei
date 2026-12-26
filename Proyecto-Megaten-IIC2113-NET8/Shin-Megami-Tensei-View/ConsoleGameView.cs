using Shin_Megami_Tensei_View.ConsoleLib;
using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei_View;

public class ConsoleGameView : IView
{
    private readonly View _view;
    private readonly char[] _letters = [ 'A', 'B', 'C', 'D' ];

    public ConsoleGameView(View view)
    {
        _view = view;
    }

    public string SelectTeamFile(string teamsFolder)
    {
        _view.WriteLine("Elige un archivo para cargar los equipos");
        string[] files = GetFileOptionsInOrder(teamsFolder);
        ShowFileOptions(files);
        string option = AskUserToSelectAnOption(0, files.Length).ToString();
        return files[Convert.ToInt32(option)];
    }
    private string[] GetFileOptionsInOrder(string teamsFolder)
    {
        string[] files = Directory.GetFiles(teamsFolder, "*.txt" );
        string[] fileNames = files.Select(Path.GetFileName).ToArray();
        Array.Sort(fileNames);
        return fileNames;
    }
    private void ShowFileOptions(string[] files)
    {
        for(int i = 0; i < files.Length; i++)
            _view.WriteLine($"{i}: {files[i]}");
    }
    public void ShowSeparator()
        => _view.WriteLine("----------------------------------------");
    
    public void ShowInvalidTeamMessage(string message)
        => _view.WriteLine(message);
    
    public void ShowTurns(int fullTurns, int blinkingTurns)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Full Turns: {fullTurns}");
        _view.WriteLine($"Blinking Turns: {blinkingTurns}");
    }
    
    public void ShowUnitsOrder(Unit[] aliveUnits)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine("Orden:");
        
        for (int i = 0; i < aliveUnits.Count(); i++)
        {
            _view.WriteLine($"{i + 1}-{aliveUnits[i].Name}");
        }
    }
    
    public void ShowGameInformation(Team firstTeam, Team secondTeam)
    {
        _view.WriteLine("----------------------------------------");
        ShowBoardInformation(firstTeam.UnitsOnBoard,firstTeam.PlayerNumber );
        ShowBoardInformation(secondTeam.UnitsOnBoard, secondTeam.PlayerNumber);
    }
    private void ShowBoardInformation(Unit[] unitsOnBoard, int playerNumber)
    {
        Unit samurai = unitsOnBoard[0];
        _view.WriteLine($"Equipo de {samurai.Name} (J{playerNumber})");
        
        for(int i = 0; i < 4; i++)
        {
            if (unitsOnBoard[i] == null)
                _view.WriteLine($"{_letters[i]}-");
            else 
                _view.WriteLine($"{_letters[i]}-{unitsOnBoard[i].GetUnitInformation()}");
        }
    }
    public int SelectUnitOption(Unit unit)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Seleccione una acción para {unit.Name}");
        _view.WriteLine(unit.GetOptions());
        return AskUserToSelectAnOption(1,unit.Options.Length);
    }
    private int AskUserToSelectAnOption(int minValue, int maxValue)
    {
        int value;
        bool wasParsePossible;
        do
        {
            string? userInput = _view.ReadLine();
            wasParsePossible = int.TryParse(userInput, out value);
        } while (!wasParsePossible || IsValueOutsideTheValidRange(minValue, value, maxValue));

        return value;
    }
    private bool IsValueOutsideTheValidRange(int minValue, int value, int maxValue)
        => value < minValue || value > maxValue;
    public int SelectAttackOption(string attacker, Unit[] objectives)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Seleccione un objetivo para {attacker}");
        for (int i = 0; i < objectives.Count(); i++)
        {
            _view.WriteLine($"{i + 1}-{objectives[i].GetUnitInformation()}");
        }
        _view.WriteLine($"{objectives.Length + 1}-Cancelar");
        return AskUserToSelectAnOption(1,objectives.Length + 1);
    }
    public int SelectInvokeOption(Monster[] monsters)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine("Seleccione un monstruo para invocar");
        for (int i = 0; i < monsters.Count(); i++)
        {
            _view.WriteLine($"{i + 1}-{monsters[i].GetUnitInformation()}");
        }
        _view.WriteLine($"{monsters.Length + 1}-Cancelar");
        return AskUserToSelectAnOption(1,monsters.Length + 1);
    }
    public int SelectPositionToInvoke(Unit[] unitsOnBoard)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine("Seleccione una posición para invocar");
        for(int i = 1; i < 4; i++)
        {
            if (unitsOnBoard[i] == null)
                _view.WriteLine($"{i}-Vacío (Puesto {i+1})");
            else 
                _view.WriteLine($"{i}-{unitsOnBoard[i].GetUnitInformation()} (Puesto {i+1})");
        }
        _view.WriteLine($"4-Cancelar");
        return AskUserToSelectAnOption(1, 4);
    }
    public void ShowGiveUpMessage(string samuraiName, int playerNumber)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"{samuraiName} (J{playerNumber}) se rinde");
    }
    public void ShowWinner(string samuraiName, int playerNumber)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Ganador: {samuraiName} (J{playerNumber})");
    }
    public int SelectSkillOption(Unit unit, Skill[] skills)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Seleccione una habilidad para que {unit.Name} use");
        for (int i = 0; i < skills.Count(); i++)
        {
            _view.WriteLine($"{i + 1}-{skills[i].Name} MP:{skills[i].Cost}");
        }
        _view.WriteLine($"{skills.Length + 1}-Cancelar");
        
        return AskUserToSelectAnOption(1,skills.Length + 1);
    }
    public void ShowActualTurn(string samurai, int playerNumber)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Ronda de {samurai} (J{playerNumber})");
    }
    public void ShowInvokeMessage(string monsterName)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"{monsterName} ha sido invocado");
    }
    public void ShowAttackMessage(string actualUnit, string attackedUnit)
        => _view.WriteLine($"{actualUnit} ataca a {attackedUnit}");
    
    public void ShowDamageMessage(string attackedUnit, int damage)
        => _view.WriteLine($"{attackedUnit} recibe {damage} de daño");
    
    public void ShowHpMessage(Unit attackedUnit)
        => _view.WriteLine($"{attackedUnit.Name} termina con " +
                           $"HP:{attackedUnit.Stats.ActualHealthPoints}/{attackedUnit.Stats.MaxHealthPoints}");
    
    public void ShowMpMessage(Unit attackedUnit)
        => _view.WriteLine($"{attackedUnit.Name} termina con " +
                           $"MP:{attackedUnit.Stats.ActualManaPoints}/{attackedUnit.Stats.MaxManaPoints}");
    
    public void ShowResistantEffect(string actualUnit, string attackedUnit)
        => _view.WriteLine($"{attackedUnit} es resistente el ataque de {actualUnit}");
    
    public void ShowWeakEffect(string actualUnit, string attackedUnit)
        => _view.WriteLine($"{attackedUnit} es débil contra el ataque de {actualUnit}");
    
    public void ShowNullEffect(string actualUnit, string attackedUnit)
        => _view.WriteLine($"{attackedUnit} bloquea el ataque de {actualUnit}");
    
    public void ShowRepelEffect(string actualUnit, string attackedUnit, int damage)
        => _view.WriteLine($"{attackedUnit} devuelve {damage} daño a {actualUnit}");
    
    public void ShowDrainEffect(string attackedUnit, int damage)
        => _view.WriteLine($"{attackedUnit} absorbe {damage} daño");
    
    public void ShowShootMessage(string actualUnit, string attackedUnit)
        => _view.WriteLine($"{actualUnit} dispara a {attackedUnit}");
    
    public void ShowMagicMessage(string actualUnit, string attackedUnit, string typeAttack)
        => _view.WriteLine($"{actualUnit} lanza {typeAttack} a {attackedUnit}");
    
    public void ShowHealMessage(string actualUnit, string healedUnit, int healing)
    {
        _view.WriteLine($"{actualUnit} cura a {healedUnit}");
        _view.WriteLine($"{healedUnit} recibe {healing} de HP");
    }
    public void ShowUsedTurns(Team team)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Se han consumido {team.UsedFullTurns} Full Turn(s) " +
                        $"y {team.UsedBlinkingTurns} Blinking Turn(s)");
        _view.WriteLine($"Se han obtenido {team.ObtainedBlinkingTurns} Blinking Turn(s)");
    }
    public void ShowHitMessage(string unit)
        => _view.WriteLine($"{unit} ha sido eliminado");
    
    public void ShowHitRepelMessage(string actualUnit, string attackedUnit)
        => _view.WriteLine($"{attackedUnit} devuelve el ataque a {actualUnit} y lo elimina");
    
    public void ShowMissMessage(string unit)
        => _view.WriteLine($"{unit} ha fallado el ataque");
    
    public void ShowLightOrDarkAttackMessage(string actualUnit, string attackedUnit, string type)
        => _view.WriteLine($"{actualUnit} ataca con {type} a {attackedUnit}");

    public void ShowReviveMessage(string actualUnit, string healedUnit, int healing)
    {
        _view.WriteLine($"{actualUnit} revive a {healedUnit}");
        _view.WriteLine($"{healedUnit} recibe {healing} de HP");
    }
    public void ShowPhysicalBuffMessage(Unit actualUnit)
        => _view.WriteLine($"{actualUnit.Name} ha cargado su siguiente ataque físico o disparo a más del doble");
    public void ShowMagicalBuffMessage(Unit actualUnit)
        => _view.WriteLine($"{actualUnit.Name} ha cargado su siguiente ataque mágico a más del doble");

    public void ShowAttackBuffMessage(Unit actualUnit)
        => _view.WriteLine($"El ataque de {actualUnit.Name} ha aumentado");
    
    public void ShowDeffenseBuffMessage(Unit actualUnit)
        => _view.WriteLine($"La defensa de {actualUnit.Name} ha aumentado");
    
    public void ShowDrainHpMessage(Unit attackedUnit, int damage)
        => _view.WriteLine($"El ataque drena {damage} HP de {attackedUnit.Name}");
    
    public void ShowDrainMpMessage(Unit attackedUnit, int damage)
        => _view.WriteLine($"El ataque drena {damage} MP de {attackedUnit.Name}");
}