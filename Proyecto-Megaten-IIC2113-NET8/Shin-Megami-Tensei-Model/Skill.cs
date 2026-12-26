namespace Shin_Megami_Tensei_Model;

public class Skill
{
    public readonly string Name;
    public readonly string Type;
    public readonly int Cost;
    public readonly int Power;
    public readonly string Target;
    public readonly string Hits;
    public readonly string Effect;

    public Skill(string name, string type, int cost, int power, string target, string hits, string effect)
    {
        Name = name;
        Type = type;
        Cost = cost;
        Power = power;
        Target = target;
        Hits = hits;
        Effect = effect;
    }
    
    public Skill Clone()
    {
        return new Skill(Name, Type, Cost, Power, Target, Hits, Effect);
    }
    
}