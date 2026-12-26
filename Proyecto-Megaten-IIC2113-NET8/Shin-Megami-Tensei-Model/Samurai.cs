namespace Shin_Megami_Tensei_Model;

public class Samurai: Unit
{
    public Samurai(string name, Stats stats, Affinities affinity, bool isOnBoard)
    {
        Name = name;
        Stats = stats;
        Affinity = affinity;
        IsOnBoard = isOnBoard;
        Options = ["Atacar", "Disparar","Usar Habilidad", "Invocar","Pasar Turno","Rendirse"];
    }

    public override string GetOptions()
    {
        return "1: Atacar\n2: Disparar\n3: Usar Habilidad\n4: Invocar\n5: Pasar Turno\n6: Rendirse";
    }

    public override string GetOptionSelected(int option)
    {
        return Options[option - 1];
    }

    public Samurai Clone()
    {
        Stats stats = Stats.Clone();
        return new Samurai(Name, stats, Affinity, IsOnBoard);
    }

}