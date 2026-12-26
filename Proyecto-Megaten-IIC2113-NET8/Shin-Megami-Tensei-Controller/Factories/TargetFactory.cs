using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei.Targets;

namespace Shin_Megami_Tensei.Factories;

public class TargetFactory
{
    public static ITargetSelector Create(
        Skill skill,
        Unit actualUnit,
        Team actualTeam,
        int hits,
        IView view)
    {
        return skill.Target switch
        {
            "Single" => new SingleTarget(actualUnit, hits, view),
            "Ally" => new SingleTarget(actualUnit, hits, view),
            "Party" => new AllTarget(hits),
            "All" => new AllTarget(hits),
            "Multi" => new MultiTarget(actualTeam, hits)
        };
    }
}