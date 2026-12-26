using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei.Data.JsonClasses;
using System.Text.Json;
namespace Shin_Megami_Tensei.Data.DataHandlers;

public static class SkillData
{
    public static Dictionary<string, Skill> CreateSkillsDictionary()
    {
        string skillsPath = Path.Combine("data", "Skills.json");
        SkillJsonInfo[] arraySkillsInfo = ReadJsonFile(skillsPath);
        return  arraySkillsInfo.ToDictionary(skill => skill.name, InstantiateSkill);
    }
    
    private static SkillJsonInfo[] ReadJsonFile(string path)
    {
        string jsonString = File.ReadAllText(path);
        return JsonSerializer.Deserialize<SkillJsonInfo[]>(jsonString);
    }
    private static Skill InstantiateSkill(SkillJsonInfo skill)
    {
        Skill newSkill = new Skill(skill.name, skill.type, skill.cost, 
                        skill.power, skill.target, skill.hits, skill.effect);
        return newSkill;
    }
    
}

