using Shin_Megami_Tensei.Exceptions;
namespace Shin_Megami_Tensei.Data.DataHandlers;
using Shin_Megami_Tensei_Model;
using Dictionaries;

public class TeamData
{
    private readonly string[] _teamsInfo;
    
    private string _firsTeamSamurai;
    private string[] _firstTeamSamuraiSkills;
    private string[] _firstTeamMonsters;
    
    private string _secondTeamSamurai;
    private string[] _secondTeamSamuraiSkills;
    private string[] _secondTeamMonsters;
    
    public TeamData(string routeTeamFile)
    {
        _teamsInfo = File.ReadAllLines(routeTeamFile);
    }
    
    public Team CreateFirstTeam()
    {
        ObtainFirstTeamInfo();
        
        Samurai samurai = SamuraiDictionary.FindSamurai(_firsTeamSamurai);
        samurai.Skills = SkillDictionary.FindSkills(_firstTeamSamuraiSkills).ToArray();
        Monster[] monsters = MonsterDictionary.FindMonsters(_firstTeamMonsters);

        int playerNumber = 1;
        return new Team(samurai, monsters, playerNumber);
    }
    
    private void ObtainFirstTeamInfo()
    {
        int index = FindIndexOfSecondTeam(_teamsInfo);
        string[] text = _teamsInfo[..index];
        _firsTeamSamurai = FindSamurai(text);
        _firstTeamMonsters = FindMonsters(text);
        _firstTeamSamuraiSkills = FindSkills(text);
    }
    
    
    private static int FindIndexOfSecondTeam(string[] text)
    {
        for(int i = 2; i < text.Length; i++)
        {
            if (text[i].Contains("Team"))
            {
                return i;
            }
        }
        return 0;
    }
    
    private static string FindSamurai(string[] text)
    {
        ValidateSamuraiTeam(text);
        return text[1].Split(" ")[1];
    }
    
    private static void ValidateSamuraiTeam(string[] text)
    {
        int samuraiCount = text.Count(line => line.Contains("[Samurai]"));
        bool theTeamIsInvalid = samuraiCount != 1;
        if (theTeamIsInvalid)
            throw new InvalidTeamException();
    }
    
    private static string[] FindMonsters(string[] text)
    {
        string[] monsters = text[2..text.Length];
        ValidateMonstersTeam(monsters);
        return monsters;
    }
    
    private static void ValidateMonstersTeam(string[] monsters)
    {
        bool hasDuplicates = monsters.GroupBy(x => x).Any(g => g.Count() > 1);
        int totalMonsters = monsters.Count();
        bool theTeamIsInvalid = hasDuplicates || totalMonsters > 7;
        if (theTeamIsInvalid)
            throw new InvalidTeamException();
    }

    private static string[] FindSkills(string[] text)
    {
        string[] skills = {};
        foreach (string line in text)
        {
            if (line.Contains('('))
            {
                skills = ConvertSkillsToArray(line);
                ValidateSkillsSamurai(skills);
            }
        }
        return skills;
    }
    private static string[] ConvertSkillsToArray(string line)
    {
        line = line.Replace(")","");
        string text = line.Split("(")[1];
        return text.Split(",");
    }
    
    private static void ValidateSkillsSamurai(string[] skills)
    {
        bool hasDuplicates = skills.GroupBy(x => x).Any(g => g.Count() > 1);
        int totalSkills = skills.Count();
        bool theTeamIsInvalid = hasDuplicates || totalSkills > 8;
        if (theTeamIsInvalid)
            throw new InvalidTeamException();
    }
    
    
    public Team CreateSecondTeam()
    {
        ObtainSecondTeamInfo();
        
        Samurai samurai = SamuraiDictionary.FindSamurai(_secondTeamSamurai);
        samurai.Skills = SkillDictionary.FindSkills(_secondTeamSamuraiSkills).ToArray();
        Monster[] monsters = MonsterDictionary.FindMonsters(_secondTeamMonsters);
        
        int playerNumber = 2;
        return new Team(samurai, monsters, playerNumber);
    }

    private void ObtainSecondTeamInfo()
    {
        int index = FindIndexOfSecondTeam(_teamsInfo);
        string[] text = _teamsInfo[index.._teamsInfo.Length];
        _secondTeamSamurai = FindSamurai(text);
        _secondTeamMonsters = FindMonsters(text);
        _secondTeamSamuraiSkills = FindSkills(text);
    }
    
}