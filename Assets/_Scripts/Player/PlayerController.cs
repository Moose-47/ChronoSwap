using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float interactRadius = 0.5f;

    InputAction moveAction;
    InputAction interactAction;

    SpriteRenderer sr;
    Animator anim;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        interactAction = InputSystem.actions.FindAction("Interact");
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        foreach (var component in FindObjectsByType<Component>(FindObjectsSortMode.None))
            if (component is Interactable interactable)
                if (Vector3.Distance(component.transform.position, transform.position + Vector3.up * 0.5f) < interactRadius + interactable.interactRadius)
                    TryPress(interactable);
    }

    void FixedUpdate()
    {
        var (inputX, inputY) = moveAction.ReadValue<Vector2>();

        transform.position += moveSpeed * Time.deltaTime * new Vector3(inputX, inputY, 0);
        anim.SetFloat("XSpeed", moveSpeed * inputX);
        anim.SetFloat("YSpeed", moveSpeed * inputY);
        if (inputX < -0.1f) sr.flipX = true;
        else if (inputX > 0.1f) sr.flipX = false;
    }

    void TryPress(Interactable interactable)
    {
        if (interactable.Type == InteractableType.Button && interactAction.WasPressedThisFrame())
        {
            interactable.Press();
            return;
        }

        if (interactable.Type == InteractableType.Switch && interactAction.WasPressedThisFrame())
        {
            if (!interactable.Pressed)
            {
                interactable.Press();
            }
            else
            {
                interactable.Release();
            }
            return;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(transform.position + Vector3.up * 0.5f, 0.5f);
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.5f, interactRadius);
    }
}
