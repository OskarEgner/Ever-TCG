using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool playerOneTurn;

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
    public void PlayAttack()
    {

    }
    public void SwitchTurn()
    {
        playerOneTurn = !playerOneTurn;
    }
}
