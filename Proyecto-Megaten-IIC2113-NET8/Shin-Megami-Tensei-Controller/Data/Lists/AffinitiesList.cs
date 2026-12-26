using Shin_Megami_Tensei.Affinities;
using Shin_Megami_Tensei.Interfaces;

namespace Shin_Megami_Tensei.Data.Lists;

public class AffinitiesList
{
    private List<IAffinityEffect> _affinities = new List<IAffinityEffect>();

    public void AddAffinity(IAffinityEffect skill)
        => _affinities.Add(skill);

    public int CountRepelAffinities()
    {
        return _affinities.Count(a => a is RepelAffinity);
    }
    public IAffinityEffect? GetPriorityAffinity()
    {
        return  _affinities
            .OrderBy<IAffinityEffect, int>(a => a.Priority)
            .FirstOrDefault();
    }
}