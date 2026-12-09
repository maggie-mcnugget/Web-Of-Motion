
using UnityEngine;
using UnityEngine.EventSystems;

public class MobileShootButton : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    public WebShooter webShooter;

    public void OnPointerDown(PointerEventData eventData)
    {
        webShooter.BeginMobileAim(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        webShooter.UpdateMobileAim(eventData.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        webShooter.EndMobileAim(eventData.position);
    }
}
