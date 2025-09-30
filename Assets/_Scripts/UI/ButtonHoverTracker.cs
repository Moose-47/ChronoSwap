using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverTracker : MonoBehaviour, IPointerEnterHandler
{
    public static System.Action<Transform> OnHover;

    public void OnPointerEnter(PointerEventData eventData)
    {
        OnHover?.Invoke(transform);
    }
}
