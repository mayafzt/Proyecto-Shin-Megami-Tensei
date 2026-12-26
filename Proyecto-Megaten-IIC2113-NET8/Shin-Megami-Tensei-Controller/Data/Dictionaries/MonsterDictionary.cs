namespace Shin_Megami_Tensei.Data.Dictionaries;
using Shin_Megami_Tensei_Model;
using DataHandlers;

public static class MonsterDictionary
{
    private static Dictionary<string, Monster> _monsters = MonsterData.CreateMonstersDictionary();

    public static Monster[] FindMonsters(string[] monsters)
    {
        Monster[] monsterInstances = new Monster[monsters.Length];
        for (int i = 0; i < monsters.Length; i++)
        {
            monsterInstances[i] = FindMonster(monsters[i]);
        }
        return monsterInstances;
    }
    
    private static Monster FindMonster(string monsterName)
    {
        Monster monster = _monsters[monsterName];
        return monster.Clone();
    }
}