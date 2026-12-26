namespace Shin_Megami_Tensei_Model;

public abstract class Unit
{
    public string Name;
    public Stats Stats;
    
    public Affinities Affinity;
    
    public string[] Options;
    public bool IsOnBoard;
    
    private Skill[] _skills;
    
    private int _offensiveGrade = 0;
    private int _defensiveGrade = 0;
    
    public double MagicalBuff = 1;
    public double PhysicalBuff = 1;
    
    public int Hits = 0;
    
    public int OffensiveGrade {
        get => _offensiveGrade;
        set => _offensiveGrade = Math.Clamp(value, -3, 3);
    }
    public int DefensiveGrade {
        get => _defensiveGrade;
        set => _defensiveGrade = Math.Clamp(value, -3, 3);
    }
    public Skill[] Skills {
        get => _skills;
        set => _skills = value;
    }
    
    public abstract string GetOptions();
    public abstract string GetOptionSelected(int option);
    
    public Skill[] GetAvailableSkills()
    {
        return Skills
            .Where(skill =>
                skill.Cost <= Stats.ActualManaPoints
                && skill.Type != "Passive"
                && (skill.Name != "Blood Ritual" || Stats.ActualHealthPoints > 1)
            )
            .ToArray();
    }

    public string GetUnitInformation()
    {
        return $"{Name} " +
               $"HP:{Stats.ActualHealthPoints}/{Stats.MaxHealthPoints} " +
               $"MP:{Stats.ActualManaPoints}/{Stats.MaxManaPoints}";
    }
}






