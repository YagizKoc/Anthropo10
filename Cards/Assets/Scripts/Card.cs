using UnityEngine;

public class Card : MonoBehaviour
{
    public CardSO cardSO;

    [Header("Cache Data")]
    public int cardID;
    public string cardName;
    public string cardType;
    public int cardAge;
    public Sprite cardSprite;
    public bool isCardSelected;

    void Start()
    {
        //Caching Data
        cardID = cardSO.cardID;
        cardName = cardSO.cardName;
        cardType = cardSO.cardType;
        cardAge = cardSO.cardAge;
        cardSprite = cardSO.cardSprite;


        SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        spriteRenderer.sprite = cardSprite;
    }

    void CardHover() 
    {
        
    }
    void CardSelect() 
    { 
        isCardSelected = true;
    }

    void CardDeselect()
    {
        isCardSelected = false;
    }
}
