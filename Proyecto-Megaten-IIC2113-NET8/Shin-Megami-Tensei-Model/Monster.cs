namespace Shin_Megami_Tensei_Model;

public class Monster: Unit
{
    public Monster(string name, Stats stats, Affinities affinity, Skill[] skills, bool isOnBoard)
    {
        Name = name;
        Stats = stats;
        Affinity = affinity;
        Skills = skills;
        IsOnBoard = isOnBoard;
        Options = ["Atacar","Usar Habilidad", "Invocar","Pasar Turno"];
    }

    public override string GetOptions()
    {
        return "1: Atacar\n2: Usar Habilidad\n3: Invocar\n4: Pasar Turno";
    }
    
    public override string GetOptionSelected(int option)
    {
        return Options[option - 1];
    }
    
    public Monster Clone()
    {
        Stats stats = Stats.Clone();
        return new Monster(Name, stats, Affinity, Skills, IsOnBoard);
    }
}