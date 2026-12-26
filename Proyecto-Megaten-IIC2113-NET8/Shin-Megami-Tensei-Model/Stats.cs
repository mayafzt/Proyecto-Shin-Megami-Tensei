namespace Shin_Megami_Tensei_Model;

public class Stats
{
    public readonly int MaxHealthPoints;
    public readonly int MaxManaPoints;
    
    public readonly double PhysicalPower; // Str
    public readonly double ShotPower;  // SKl
    public readonly double MagicPower; // Mag
    public readonly int AttackOrder; // Spd
    public readonly int SkillEffectiveness; // Lck
    
    private int _actualHealthPoints;
    private int _actualManaPoints;
    
    public int ActualHealthPoints
    {
        get => _actualHealthPoints;
        set => _actualHealthPoints = Math.Clamp(value, 0, MaxHealthPoints);
    }
    public int ActualManaPoints
    {
        get => _actualManaPoints;
        set => _actualManaPoints = Math.Clamp(value, 0, MaxManaPoints);
    }
    
    public Stats(int hp, int mp, double str, double skl, double mag, int spd, int lck)
    {
        MaxHealthPoints = hp;
        ActualHealthPoints = hp;
        MaxManaPoints = mp;
        ActualManaPoints = mp;
        PhysicalPower = str;
        ShotPower = skl;
        MagicPower = mag;
        AttackOrder = spd;
        SkillEffectiveness = lck;
    }

    public Stats Clone()
    {
        return new Stats(MaxHealthPoints, MaxManaPoints, PhysicalPower,
            ShotPower,MagicPower, AttackOrder, SkillEffectiveness);
    }
}