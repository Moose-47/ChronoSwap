using UnityEngine;

public class Interactable : MonoBehaviour
{
    public float interactRadius = 1.5f;

    [SerializeField] bool pressed;
    public bool Pressed => pressed;

    [SerializeField] InteractableType type;
    public InteractableType Type => type;

    public virtual void Press()
    {
        if (Pressed) return;
        pressed = true;
    }

    public virtual void Release()
    {
        if (!Pressed) return;
        pressed = false;
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(transform.position, 0.5f);
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}
