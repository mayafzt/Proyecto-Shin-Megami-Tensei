using Shin_Megami_Tensei.Exceptions;
using Shin_Megami_Tensei.Interfaces;

namespace Shin_Megami_Tensei.SkillEffects;
public class CancelOption : ISkillEffect
{
    public void ApplyEffect()
    {
        throw new CancelOptionException(""); 
    }
}