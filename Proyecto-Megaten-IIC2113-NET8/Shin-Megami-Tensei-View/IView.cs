using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei_View;

public interface IView
{
    void ShowSeparator(); 
    void ShowInvalidTeamMessage(string message);
    void ShowActualTurn(string samurai, int playerNumber);
    void ShowTurns(int fullTurns, int blinkingTurns);
    void ShowUnitsOrder(Unit[] aliveUnits); 
    void ShowGameInformation(Team firstTeam, Team secondTeam);
    int SelectUnitOption(Unit unit);
    int SelectAttackOption(string attacker, Unit[] objectives);
    int SelectInvokeOption(Monster[] monsters);
    int SelectPositionToInvoke(Unit[] unitsOnBoard);
    void ShowInvokeMessage(string monsterName); 
    void ShowGiveUpMessage(string samuraiName, int playerNumber);
    void ShowWinner(string samuraiName, int playerNumber);
    string SelectTeamFile(string teamsFolder);
    void ShowUsedTurns(Team team);
    int SelectSkillOption(Unit unit, Skill[] skills);
    void ShowAttackMessage(string actualUnit, string attackedUnit);
    void ShowShootMessage(string actualUnit, string attackedUnit);
    void ShowMagicMessage(string actualUnit, string attackedUnit, string typeAttack);
    void ShowWeakEffect(string actualUnit, string attackedUnit);
    void ShowResistantEffect(string actualUnit, string attackedUnit);
    void ShowNullEffect(string actualUnit, string attackedUnit);
    void ShowRepelEffect(string actualUnit, string attackedUnit, int damage);
    void ShowDrainEffect(string attackedUnit, int damage);
    void ShowDamageMessage(string attackedUnit, int damage);
    void ShowHpMessage(Unit attackedUnit);
    void ShowMpMessage(Unit attackedUnit);
    void ShowHitMessage(string unit);
    void ShowHitRepelMessage(string actualUnit, string attackedUnit);
    void ShowMissMessage(string unit);
    void ShowLightOrDarkAttackMessage(string actualUnit, string attackedUnit, string type);
    void ShowHealMessage(string actualUnit, string healedUnit, int healing);
    void ShowReviveMessage(string actualUnit, string healedUnit, int healing);
    void ShowPhysicalBuffMessage(Unit actualUnit);
    void ShowMagicalBuffMessage(Unit actualUnit);
    void ShowAttackBuffMessage(Unit actualUnit);
    void ShowDeffenseBuffMessage(Unit actualUnit);
    void ShowDrainHpMessage(Unit attackedUnit, int damage);
    void ShowDrainMpMessage(Unit attackedUnit, int damage);
}