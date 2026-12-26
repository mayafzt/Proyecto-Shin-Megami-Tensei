namespace Shin_Megami_Tensei.Data.JsonClasses;

public class MonsterJsonInfo
{
    public string name { get; set; }
    public StatsJsonInfo stats { get; set; }
    public AffinityJsonInfo affinity { get; set; }
    public string[] skills { get; set; }
}