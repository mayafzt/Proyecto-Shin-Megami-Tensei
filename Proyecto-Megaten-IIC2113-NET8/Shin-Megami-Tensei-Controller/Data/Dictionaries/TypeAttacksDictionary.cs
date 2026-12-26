namespace Shin_Megami_Tensei.Data.Dictionaries;

public class TypeAttacksDictionary
{
    private static readonly Dictionary<string, string> TypeAttacks = new ()
    {
        { "Fire", "fuego" },
        { "Ice", "hielo" },
        { "Elec", "electricidad" },
        { "Force", "viento" },
        { "Almighty", "un ataque todo poderoso" },
        { "Light", "luz" },
        { "Dark", "oscuridad" }
    };
        
    public static string TranslateTypeAttack(string type)
    {
        return TypeAttacks[type];
    }
}