using UnityEngine;
using System.Collections.Generic;

public class HandManager : MonoBehaviour
{
    public int cardAmount;

    [SerializeField] List<GameObject> deck = new();
    
    List<GameObject> hand = new();

    List<GameObject> discardPile = new();

    private void Awake()
    {
        RandomizeHand();
    }
    public void RandomizeHand()
    {
        for (int i = 0; i < cardAmount; i++)
        {
            GameObject card = deck[(int)Random.Range(0, deck.Count - 1)];
            deck.Remove(card);
            hand.Add(card);

            card = Instantiate(card, transform);
        }
    }
    public void PlayCard()
    {

    }
    public void DrawCard()
    {

    }
    public void DiscardCard()
    {

    }
}
