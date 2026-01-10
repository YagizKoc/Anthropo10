using UnityEngine;

public class CardInteraction : MonoBehaviour
{
    [Header("Hover")]
    public float hoverScale = 1.15f;
    public float hoverHeight = 0.4f;
    public float hoverSpeed = 10f;

    [Header("Selection")]
    public float selectedHeight = 0.7f;
    public float selectedScale = 1.2f;

    private Vector3 baseLocalPos;
    private Vector3 baseLocalScale;
    private bool isHovered;
    private bool isSelected;

    void Start()
    {
        baseLocalPos = transform.localPosition;
        baseLocalScale = transform.localScale;
    }

    void Update()
    {
        Vector3 targetPos = baseLocalPos;
        Vector3 targetScale = baseLocalScale;

        if (isSelected)
        {
            targetPos += -Vector3.forward * selectedHeight;
            targetScale = baseLocalScale * selectedScale;
        }
        else if (isHovered)
        {
            targetPos += -Vector3.forward * hoverHeight;
            targetScale = baseLocalScale * hoverScale;
        }

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPos,
            Time.deltaTime * hoverSpeed
        );

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * hoverSpeed
        );
    }

    void OnMouseEnter()
    {
        isHovered = true;
    }

    void OnMouseExit()
    {
        isHovered = false;
    }

    void OnMouseDown()
    {
        isSelected = !isSelected;
    }

    private void OnDestroy()
    {
        Destroy(gameObject);
    }
}
