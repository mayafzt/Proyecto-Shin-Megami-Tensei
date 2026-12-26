using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei.Interfaces;

namespace Shin_Megami_Tensei.SkillEffects.SpecificSkills;

public class DefendersGaze : ISkillEffect
{
    private readonly Team _actualTeam;
    private readonly Unit _actualUnit;
    private readonly Skill _skill;
    
    public DefendersGaze(Team actualTeam, Unit actualUnit, Skill skill)
    {
        _actualTeam = actualTeam;
        _actualUnit = actualUnit;
        _skill = skill;
    }

    public void ApplyEffect()
    {
        ConsumeTurns(_actualTeam);
        _actualTeam.BlinkingTurns += 3;
        _actualTeam.ObtainedBlinkingTurns += 3;
        _actualUnit.Stats.ActualManaPoints -= _skill.Cost;
    }

    private void ConsumeTurns(Team team)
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