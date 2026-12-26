using Shin_Megami_Tensei_GUI;
using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei_View;

public class GuiGameView : IView
{
    private readonly SMTGUI _gui;
    private readonly GuiStateBuilder _stateBuilder = new ();
    private IState _state;
    private IClickedElement _clickedElement;

    private string _loser = "";
    private string _winner = "";

    public GuiGameView(SMTGUI view)
    {
        _gui = view;
    }
    public string SelectTeamFile(string teamsFolder)
    {
        string fileName = "guiformat.txt";
        WriteTeamFile(teamsFolder, fileName);
        return fileName;
    }

    private void WriteTeamFile(string teamsFolder, string fileName)
    {
        ITeamInfo team1 = _gui.GetTeamInfo(1); 
        ITeamInfo team2 = _gui.GetTeamInfo(2);
        
        string team1Text = "Player 1 Team\n" + GetFormatedTeam(team1);
        string team2Text = "Player 2 Team\n" + GetFormatedTeam(team2);

        string content = team1Text + "\n" + team2Text;
        string filePath = Path.Combine(teamsFolder, fileName);
        File.WriteAllText(filePath, content);
    }
    
    private string GetFormatedTeam(ITeamInfo team)
    {
        string name = team.SamuraiName;
        string skills = team.SkillNames.Length > 0
            ? $" ({string.Join(",", team.SkillNames)})"
            : "";

        string demons = team.DemonNames.Length > 0
            ? "\n" + string.Join("\n", team.DemonNames)
            : "";

        return $"[Samurai] {name}{skills}{demons}";
    }
    public void ShowInvalidTeamMessage(string message)
        => _gui.ShowEndGameMessage(message + "\t :(");
    
    public void ShowTurns(int fullTurns, int blinkingTurns) 
        => _stateBuilder.SetTurns(fullTurns, blinkingTurns); 
    
    public void ShowGameInformation(Team firstTeam, Team secondTeam)
        => _stateBuilder.SetTeams(firstTeam, secondTeam);
    
    public void ShowUnitsOrder(Unit[] aliveUnits)
        => _stateBuilder.SetOrder(aliveUnits);
    
    public int SelectUnitOption(Unit unit)
    {
        _stateBuilder.SetOptions(unit.Options);
        UpdateState();
        do {
            _clickedElement = _gui.GetClickedElement();
        } while (!(_clickedElement.Type == ClickedElementType.Button && unit.Options.Contains(_clickedElement.Text)));

        return Array.IndexOf(unit.Options, _clickedElement.Text) + 1;
    }

    private void UpdateState()
    {
        _state = _stateBuilder.Build();
        _gui.Update(_state);
    }
    
    public int SelectAttackOption(string attacker, Unit[] objectives)
    {
        string[] options = objectives.Select(unit => unit.Name).Append("Cancelar").ToArray();
        DisplayCancelButton();
        do {
            _clickedElement = _gui.GetClickedElement();
            
        } while (!( (_clickedElement.Type == ClickedElementType.UnitInBoard 
                     && options.Contains(_clickedElement.Text)) 
                    || _clickedElement.Type == ClickedElementType.Button ));

        return Array.IndexOf(options, _clickedElement.Text) + 1;
    }

    private void DisplayCancelButton()
    {
        _stateBuilder.SetOptions(["Cancelar"]);
        UpdateState();
    }
    
    public int SelectInvokeOption(Monster[] monsters)
    {
        string[] options = monsters.Select(unit => unit.Name).Append("Cancelar").ToArray();
        DisplayCancelButton();
        
        do {
            _clickedElement = _gui.GetClickedElement();
        } while (!( (_clickedElement.Type == ClickedElementType.UnitInReserve 
                   && options.Contains(_clickedElement.Text)) 
                  || _clickedElement.Type == ClickedElementType.Button ));
        
        return Array.IndexOf(options, _clickedElement.Text) + 1 ;
    }
    
    public int SelectSkillOption(Unit unit, Skill[] skills)
    {
        string[] options = skills.Select(unit => unit.Name).Append("Cancelar").ToArray();
        _stateBuilder.SetOptions(options);
        UpdateState();
        do {
            _clickedElement = _gui.GetClickedElement();
        } while (!(_clickedElement.Type == ClickedElementType.Button 
                   && options.Contains(_clickedElement.Text)));
        
        return Array.IndexOf(options, _clickedElement.Text) + 1;
    }
    
    public int SelectPositionToInvoke(Unit[] unitsOnBoard)
    {
        string[] positions = ["Puesto 2", "Puesto 3", "Puesto 4", "Cancelar"];
        _stateBuilder.SetOptions(positions);
        UpdateState();
        do {
            _clickedElement = _gui.GetClickedElement();
        } while (!(_clickedElement.Type == ClickedElementType.Button 
                   && positions.Contains(_clickedElement.Text)));
        
        return Array.IndexOf(positions, _clickedElement.Text) + 1;
    }
    
    public void ShowGiveUpMessage(string samuraiName, int playerNumber)
        => _loser = $"\n \n \n {samuraiName} (J{playerNumber}) se rinde" + "\t :(";

    public void ShowWinner(string samuraiName, int playerNumber)
    {
        _winner = $"\n \nGanador: {samuraiName} (J{playerNumber})" + "\t :D";
        _gui.ShowEndGameMessage(_loser + _winner);
    }
    
    public void ShowSeparator()
        => Console.WriteLine("----------------------------------------");
    public void ShowActualTurn(string samurai, int playerNumber)
    { 
        ShowSeparator();
        Console.WriteLine($"Ronda de {samurai} (J{playerNumber})");
    }
    public void ShowInvokeMessage(string monsterName)
    {
        ShowSeparator();
        Console.WriteLine($"{monsterName} ha sido invocado");
    }
    public void ShowAttackMessage(string actualUnit, string attackedUnit)
        => Console.WriteLine($"{actualUnit} ataca a {attackedUnit}");
    
    public void ShowDamageMessage(string attackedUnit, int damage)
        => Console.WriteLine($"{attackedUnit} recibe {damage} de daño");
    
    public void ShowHpMessage(Unit attackedUnit)
        => Console.WriteLine($"{attackedUnit.Name} termina con " +
                             $"HP:{attackedUnit.Stats.ActualHealthPoints}/{attackedUnit.Stats.MaxHealthPoints}");
    
    public void ShowMpMessage(Unit attackedUnit)
        => Console.WriteLine($"{attackedUnit.Name} termina con " +
                             $"MP:{attackedUnit.Stats.ActualManaPoints}/{attackedUnit.Stats.MaxManaPoints}");
    
    public void ShowResistantEffect(string actualUnit, string attackedUnit)
        => Console.WriteLine($"{attackedUnit} es resistente el ataque de {actualUnit}");
    
    public void ShowWeakEffect(string actualUnit, string attackedUnit)
        => Console.WriteLine($"{attackedUnit} es débil contra el ataque de {actualUnit}");
    
    public void ShowNullEffect(string actualUnit, string attackedUnit)
        => Console.WriteLine($"{attackedUnit} bloquea el ataque de {actualUnit}");
    
    public void ShowRepelEffect(string actualUnit, string attackedUnit, int damage)
        => Console.WriteLine($"{attackedUnit} devuelve {damage} daño a {actualUnit}");
    
    public void ShowDrainEffect(string attackedUnit, int damage)
        => Console.WriteLine($"{attackedUnit} absorbe {damage} daño");
    
    public void ShowShootMessage(string actualUnit, string attackedUnit)
        => Console.WriteLine($"{actualUnit} dispara a {attackedUnit}");
    
    public void ShowMagicMessage(string actualUnit, string attackedUnit, string typeAttack)
        => Console.WriteLine($"{actualUnit} lanza {typeAttack} a {attackedUnit}");
    
    public void ShowHealMessage(string actualUnit, string healedUnit, int healing)
    {
        Console.WriteLine($"{actualUnit} cura a {healedUnit}");
        Console.WriteLine($"{healedUnit} recibe {healing} de HP");
    }
    public void ShowUsedTurns(Team team)
    {
        ShowSeparator();
        Console.WriteLine($"Se han consumido {team.UsedFullTurns} Full Turn(s) " +
                          $"y {team.UsedBlinkingTurns} Blinking Turn(s)");
        Console.WriteLine($"Se han obtenido {team.ObtainedBlinkingTurns} Blinking Turn(s)");
    }
    public void ShowHitMessage(string unit)
        => Console.WriteLine($"{unit} ha sido eliminado");
    
    public void ShowHitRepelMessage(string actualUnit, string attackedUnit)
        => Console.WriteLine($"{attackedUnit} devuelve el ataque a {actualUnit} y lo elimina");
    
    public void ShowMissMessage(string unit)
        => Console.WriteLine($"{unit} ha fallado el ataque");
    
    public void ShowLightOrDarkAttackMessage(string actualUnit, string attackedUnit, string type)
        => Console.WriteLine($"{actualUnit} ataca con {type} a {attackedUnit}");

    public void ShowReviveMessage(string actualUnit, string healedUnit, int healing)
    {
        Console.WriteLine($"{actualUnit} revive a {healedUnit}");
        Console.WriteLine($"{healedUnit} recibe {healing} de HP");
    }
    public void ShowPhysicalBuffMessage(Unit actualUnit)
        => Console.WriteLine($"{actualUnit.Name} ha cargado su siguiente ataque físico o disparo a más del doble");
    public void ShowMagicalBuffMessage(Unit actualUnit)
        => Console.WriteLine($"{actualUnit.Name} ha cargado su siguiente ataque mágico a más del doble");

    public void ShowAttackBuffMessage(Unit actualUnit)
        => Console.WriteLine($"El ataque de {actualUnit.Name} ha aumentado");
    
    public void ShowDeffenseBuffMessage(Unit actualUnit)
        => Console.WriteLine($"La defensa de {actualUnit.Name} ha aumentado");
    
    public void ShowDrainHpMessage(Unit attackedUnit, int damage)
        => Console.WriteLine($"El ataque drena {damage} HP de {attackedUnit.Name}");
    
    public void ShowDrainMpMessage(Unit attackedUnit, int damage)
        => Console.WriteLine($"El ataque drena {damage} MP de {attackedUnit.Name}");
    
    
    
}