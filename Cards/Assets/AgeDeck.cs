using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Rendering.GPUSort;

public class AgeDeck : MonoBehaviour
{
    public List<CardSO> cardDeck = new List<CardSO>();
    public int age;
    public GameObject card;
    int drawnCardID;
    public GameObject drawnCard;
    CardSO drawnCardSO;
    public GameObject cardPrefab;
    public HandManager handManager; // inspector'dan bağla

    private void Start()
    {
        Shuffle(cardDeck);
    }
    private void Shuffle(List<CardSO> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            CardSO temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    private CardSO DrawCard()
    {
        if (cardDeck.Count == 0) return null;

        CardSO drawn = cardDeck[cardDeck.Count - 1];
        cardDeck.RemoveAt(cardDeck.Count - 1);

        GameObject spawned = Instantiate(cardPrefab);
        Card cardComp = spawned.GetComponent<Card>();
        cardComp.cardSO = drawn; // Card.Start() içinde veriler cached edilecek

        // HandManager'e ekle (o parent'a alır ve layout yapar)
        handManager.AddCardToHand(spawned);

        return drawn;
    }


    void OnMouseDown()
    {
        if(cardDeck == null)
            return;
        if (cardDeck.Count == 0)
            return;

        DrawCard();
    }

}
