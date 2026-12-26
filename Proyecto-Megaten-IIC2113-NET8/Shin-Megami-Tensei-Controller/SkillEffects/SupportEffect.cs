using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei.Interfaces;

namespace Shin_Megami_Tensei.SkillEffects;

public class SupportEffect : ISkillEffect
{
    public virtual void ApplyEffect(){}
    
    protected void ConsumeTurns(Team team)
    {
        if (team.BlinkingTurns > 0)
        {
            team.BlinkingTurns--;
            team.UsedBlinkingTurns++;
        }
        else if (team.FullTurns > 0)
        {
            team.FullTurns--;
            team.UsedFullTurns++;
        }
    }
}