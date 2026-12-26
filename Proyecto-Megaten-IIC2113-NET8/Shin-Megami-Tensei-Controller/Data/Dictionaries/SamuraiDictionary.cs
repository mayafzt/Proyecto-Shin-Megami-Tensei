namespace Shin_Megami_Tensei.Data.Dictionaries;
using Shin_Megami_Tensei_Model;

public static class SamuraiDictionary
{
    private static Dictionary<string, Samurai> _samurais = SamuraiData.CreateSamuraiDictionary();

    public static Samurai FindSamurai(string samuraiName)
    {
        Samurai samurai = _samurais[samuraiName];
        return samurai.Clone();
    }
}