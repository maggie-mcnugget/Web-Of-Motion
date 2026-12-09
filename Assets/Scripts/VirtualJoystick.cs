
using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    [Header("Joystick References")]
    public RectTransform background;
    public RectTransform handle;

    public float Horizontal { get; private set; }
    public float Vertical { get; private set; }
    public bool IsBeingUsed { get; private set; }

    public void OnPointerDown(PointerEventData eventData)
    {
        IsBeingUsed = true;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 localPosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out localPosition
        );

        float radius = background.rect.width / 2f;

        Vector2 input = localPosition / radius;
        input = Vector2.ClampMagnitude(input, 1f);

        Horizontal = input.x;
        Vertical = input.y;

        handle.anchoredPosition = input * radius;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        IsBeingUsed = false;
        Horizontal = 0f;
        Vertical = 0f;
        handle.anchoredPosition = Vector2.zero;
    }
}
