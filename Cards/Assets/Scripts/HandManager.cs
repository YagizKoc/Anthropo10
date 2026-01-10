using UnityEngine;
using System.Collections.Generic;

public class HandManager : MonoBehaviour
{
    public Transform handParent;
    public float spacing = 1.2f;
    public float moveSpeed = 10f;
    public List<GameObject> handCards = new List<GameObject>();

    void Update()
    {
        SmoothLayout();
    }

    public void AddCardToHand(GameObject card)
    {
        card.transform.SetParent(handParent, false);

        card.transform.localPosition = Vector3.zero;
        card.transform.localRotation = Quaternion.identity;

        handCards.Add(card);
        UpdateTargetPositions();
    }


    private List<Vector3> targetPositions = new List<Vector3>();

    private void UpdateTargetPositions()
    {
        targetPositions.Clear();

        float totalWidth = (handCards.Count - 1) * spacing;
        float startX = -totalWidth / 2f;

        for (int i = 0; i < handCards.Count; i++)
        {
            Vector3 pos = new Vector3(startX + i * spacing, 0, 0);
            targetPositions.Add(pos);
        }
    }

    private void SmoothLayout()
    {
        for (int i = 0; i < handCards.Count; i++)
        {
            GameObject card = handCards[i];

            // Smooth move
            card.transform.localPosition =
                Vector3.Lerp(card.transform.localPosition,targetPositions[i],Time.deltaTime * moveSpeed);

            card.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            SpriteRenderer sr = card.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
                sr.sortingOrder = 10 + i;
        }
    }
}
