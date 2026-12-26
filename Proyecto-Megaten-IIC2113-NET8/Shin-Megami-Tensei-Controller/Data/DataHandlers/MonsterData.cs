namespace Shin_Megami_Tensei.Data.DataHandlers;
using Shin_Megami_Tensei_Model;
using System.Text.Json;
using JsonClasses;
using Dictionaries;

public static class MonsterData
{
    public static Dictionary<string, Monster> CreateMonstersDictionary()
    {
        string monstersPath = Path.Combine("data", "Monsters.json");
        MonsterJsonInfo[] arrayMonstersInfo = ReadJsonFile(monstersPath);
        return arrayMonstersInfo.ToDictionary(unit => unit.name, InstantiateMonster);
    }
    
    private static MonsterJsonInfo[] ReadJsonFile(string path)
    {
        string jsonString = File.ReadAllText(path);
        return JsonSerializer.Deserialize<MonsterJsonInfo[]>(jsonString);
    }
    
    private static Monster InstantiateMonster(MonsterJsonInfo monster)
    {
        Monster newMonster = new Monster(
            monster.name,
            new Stats(monster.stats.HP, monster.stats.MP, monster.stats.Str, 
                monster.stats.Skl, monster.stats.Mag, monster.stats.Spd, monster.stats.Lck),
            new Affinities(monster.affinity.Phys,  monster.affinity.Gun, monster.affinity.Fire, monster.affinity.Ice, 
                monster.affinity.Elec, monster.affinity.Force, monster.affinity.Light, monster.affinity.Dark),
            SkillDictionary.FindSkills(monster.skills).ToArray(),
            false);
        return newMonster;
    }
    
    

    
}

