using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Exceptions;
using Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei.SkillEffects;
using Shin_Megami_Tensei.SkillEffects.BuffEffects;
using Shin_Megami_Tensei.SkillEffects.OffensiveEffect;
using Shin_Megami_Tensei.SkillEffects.SpecificSkills;

namespace Shin_Megami_Tensei.Factories;

public class SkillEffectFactory
{
    public static ISkillEffect Create(
        Skill usedSkill,
        Unit actualUnit,
        Team actualTeam,
        Team reservedTeam,
        IView view)
    {
        if (usedSkill.Type == "Phys")
        {
            return new PhysicalAttack(actualUnit, actualTeam, reservedTeam, usedSkill, view);
        }
        if (usedSkill.Type == "Gun")
        {
            return new ShootAttack(actualUnit, actualTeam, reservedTeam, usedSkill, view);
        }
        if (usedSkill.Type == "Fire")
        {
            return new MagicalAttack(actualUnit, actualTeam, reservedTeam, usedSkill, view);
        }
        if (usedSkill.Type == "Ice")
        {
            return new MagicalAttack(actualUnit, actualTeam, reservedTeam, usedSkill, view);
        }
        if (usedSkill.Type == "Elec")
        {
            return new MagicalAttack(actualUnit, actualTeam, reservedTeam, usedSkill, view);
        }
        if (usedSkill.Type == "Force")
        {
            return new MagicalAttack(actualUnit, actualTeam, reservedTeam, usedSkill, view);
        }
        if (usedSkill.Type == "Light")
        {
            return new InstantKillEffect(actualUnit, actualTeam, reservedTeam, usedSkill, view);
        }
        if (usedSkill.Type == "Dark")
        {
            return new InstantKillEffect(actualUnit, actualTeam, reservedTeam, usedSkill, view);
        }
        if (usedSkill.Name.Contains("dia", StringComparison.OrdinalIgnoreCase))
        {
            return new HealEffect(actualUnit, actualTeam, usedSkill, view);
        }
        if (usedSkill.Name == "Recarmdra")
        {
            return new Recarmdra(actualUnit, actualTeam, usedSkill, view);
        }
        if (usedSkill.Name.Contains("recarm", StringComparison.OrdinalIgnoreCase))
        {
            return new ReviveEffect(actualUnit, actualTeam, usedSkill, view);
        }
        if (usedSkill.Name == "Invitation")
        {
            Monster[] monsters = actualTeam.GetAllReservedMonsters();
            return new InvocationEffect(actualUnit, actualTeam, monsters, usedSkill, view);
        }
        if (usedSkill.Name == "Sabbatma")
        {
            Monster[] monsters = actualTeam.GetReservedMonsters();
            return new InvocationEffect(actualUnit, actualTeam, monsters, usedSkill, view);
        }
        if (usedSkill.Name == "Bad Company")
        {
            Monster[] monsters = actualTeam.GetReservedMonsters();
            if (monsters.Length > 0)
                return new BadCompany(actualUnit, actualTeam, monsters, usedSkill, view);
        }
        if (usedSkill.Effect.Contains("drain", StringComparison.OrdinalIgnoreCase))
        {
            return new AlmightAttack(actualUnit, actualTeam, reservedTeam, usedSkill, view);
        }
        if (usedSkill.Type == "Almighty")
        {
            return new MagicalAttack(actualUnit, actualTeam, reservedTeam, usedSkill, view);
        }
        if (usedSkill.Name == "Charge")
        {
            return new PhysicalBuff(actualUnit, actualTeam, usedSkill, view);
        }
        if (usedSkill.Name == "Concentrate")
        {
            return new MagicalBuff(actualUnit, actualTeam, usedSkill, view);
        }
        if (usedSkill.Name == "Blood Ritual")
        {
            return new BloodRitual(actualUnit, actualTeam, usedSkill, view);
        }
        if (usedSkill.Name == "Gather Spirit Energy")
        {
            return new MagicalBuff(actualUnit, actualTeam, usedSkill, view);
        }
        if (usedSkill.Name == "Defender's Gaze")
        {
            return new DefendersGaze(actualTeam, actualUnit, usedSkill);
        }
        if (usedSkill.Name == "Dark Energy")
        {
            return new PhysicalBuff(actualUnit, actualTeam, usedSkill, view);
        }
        if (usedSkill.Name == "Trafuri")
        {
            throw new GameEndException(reservedTeam, actualTeam);
        }
        return new CancelOption();
    }
}