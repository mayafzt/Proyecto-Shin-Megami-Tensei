using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei.Data.DataHandlers;

namespace Shin_Megami_Tensei.Data.Dictionaries;


public static class SkillDictionary
{
    private static Dictionary<string, Skill> _skills = SkillData.CreateSkillsDictionary();

    public static Skill[] FindSkills(string[] skills)
    {
        Skill[] skillsInstances = new Skill[skills.Length];

        for (int i = 0; i < skills.Length; i++)
        {
            Skill skill = FindSkill(skills[i]);
            skillsInstances[i] = skill;
        }
        return skillsInstances;
    }
    private static Skill FindSkill(string skillName)
    {
        Skill skill = _skills[skillName];
        return skill.Clone();
    }
    
    
}