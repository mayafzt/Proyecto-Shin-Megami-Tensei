namespace Shin_Megami_Tensei.Interfaces;
using Shin_Megami_Tensei_Model;

public interface IAffinityEffect
{
    int Priority { get; set; }
    void RespondToAttack(double actualDamage);
    void RespondToInstantKill(int skillPower);
    void ConsumeTurns(Team team);
    void ShowDamagedUnitHp();
}