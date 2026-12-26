using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei.Affinities;
using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei.Factories;

public static class AffinityFactory
{
    public static IAffinityEffect Create(
        string affinity,
        Unit actualUnit,
        Unit attackedUnit,
        IView view)
    {
        return affinity switch
        {
            "-" => new NeutralAffinity(actualUnit, attackedUnit, view),
            "Wk" => new WeakAffinity(actualUnit, attackedUnit, view),
            "Rs" => new ResistAffinity(actualUnit, attackedUnit, view),
            "Nu" => new NullAffinity(actualUnit, attackedUnit, view),
            "Rp" => new RepelAffinity(actualUnit, attackedUnit, view),
            "Dr" => new DrainAffinity(attackedUnit, view)
        };
    }
}