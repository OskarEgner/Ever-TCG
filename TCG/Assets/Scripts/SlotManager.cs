using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class SlotManager : MonoBehaviour
{
    [Header("Creature")]
    [SerializeField] GameObject creatureSlot;

    [Header("health")]
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] UnityEngine.UI.Image healthImage;

    [Header("Power")]
    [SerializeField] GameObject powerSlot;

    [Header("Debuff")]
    [SerializeField] GameObject debuffSlot;

    public Card creature;

    public void updateCreature()
    {
        creature = creatureSlot.GetComponentInChildren<Card>();
    }
    public void UpdateHealth(int change)
    {
        creature.Healthchange(change);
    }
}
