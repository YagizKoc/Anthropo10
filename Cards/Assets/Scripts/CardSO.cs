using UnityEngine;

[CreateAssetMenu(fileName = "CardSO", menuName = "Scriptable Objects/CardSO")]
public class CardSO : ScriptableObject
{
    public int cardID;
    public string cardName;
    public string cardType;
    public int cardAge;
    public Sprite cardSprite;

}
