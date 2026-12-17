using TMPro;
using UnityEngine;

public class Card : MonoBehaviour
{
    public int maxHealth;
    public int lightDamage;
    public int heavyDamage;

    int currentHealth;

    public void Healthchange(int change)
    {
        currentHealth += change;
    }
}
