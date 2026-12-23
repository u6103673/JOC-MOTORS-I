using UnityEngine;
using UnityEngine.EventSystems;

public class ToastClickForwarder : MonoBehaviour, IPointerClickHandler, IDragHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public ToastFeedingSystem toastSystem;

    public void OnPointerClick(PointerEventData eventData)
    {
        if(toastSystem != null)
        {
            toastSystem.OnPointerClick(eventData);
        }
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (toastSystem != null)
        {
            toastSystem.OnDrag(eventData);
        }
    }
}
