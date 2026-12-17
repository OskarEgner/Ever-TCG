using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public bool isTurn;

    [SerializeField] TurnManager opponent;
    [SerializeField] SlotManager activeSlot;

    [Header("Turn Phases")]
    public bool creaturePhase;
    public bool resourcePhase;
    public bool PowerPhase;
    public bool attackPhase;

    public void PlayCreature()
    {

    }
    public void PlayResource()
    {

    }
    public void PlayPower()
    {

    }
    public void PlayAttack(AttackType type)
    {
        if (type == AttackType.lightAttack)
            opponent.activeSlot.UpdateHealth(activeSlot.creature.lightDamage);

        if (type == AttackType.heavyAttack)
            opponent.activeSlot.UpdateHealth(activeSlot.creature.heavyDamage);
    }
    public void SwitchTurn()
    {
        isTurn = false;
    }
}
