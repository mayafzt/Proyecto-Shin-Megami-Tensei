namespace Shin_Megami_Tensei.Data;
using Shin_Megami_Tensei_Model;
using System.Text.Json;
using JsonClasses;

public static class SamuraiData
{
    
    public static Dictionary<string, Samurai> CreateSamuraiDictionary()
    {
        string samuraiPath = Path.Combine("data", "Samurai.json");
        SamuraiJsonInfo[] arraySamuraiInfo = ReadJsonFile(samuraiPath);
        return arraySamuraiInfo.ToDictionary(samurai => samurai.name, InstantiateSamurai);
    }

    private static SamuraiJsonInfo[] ReadJsonFile(string path)
    {
        string jsonString = File.ReadAllText(path);
        return JsonSerializer.Deserialize<SamuraiJsonInfo[]>(jsonString);
    }
    
    private static Samurai InstantiateSamurai(SamuraiJsonInfo samurai)
    {
        Samurai newSamurai = new Samurai(
            samurai.name,
            new Stats(samurai.stats.HP, samurai.stats.MP, samurai.stats.Str, samurai.stats.Skl, 
                samurai.stats.Mag, samurai.stats.Spd, samurai.stats.Lck),
            new Affinities(samurai.affinity.Phys, samurai.affinity.Gun, samurai.affinity.Fire, samurai.affinity.Ice, 
                samurai.affinity.Elec, samurai.affinity.Force, samurai.affinity.Light, samurai.affinity.Dark), 
            false);
        return newSamurai;
    }
    
    
}



