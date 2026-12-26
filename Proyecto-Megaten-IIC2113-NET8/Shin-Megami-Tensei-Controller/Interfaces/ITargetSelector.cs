using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei.Interfaces;

public interface ITargetSelector
{
    Unit[] GetAliveObjectives(Team team);
    Unit[] GetDeathObjectives(Team team);
}