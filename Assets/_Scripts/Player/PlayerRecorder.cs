using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRecorder : MonoBehaviour
{
    [Header("Recording Settings")]
    public float recordInterval = 1f / 60f; //60 FPS recording
    public float recordTimer = 0f;

    [HideInInspector]
    public List<PlayerRecordingFrame> recording = new();

    [Header("Rewind Settings")]
    public bool isRewinding = false;
    public float rewindDuration = 3f;
    public float rewindTimer = 0f;
    private int rewindFrameCount;

    public event Action OnRewindComplete;

    private InputAction interactAction;

    private float interactRadius = 5f;

    private Rigidbody rb;
    private Animator anim;
    private SpriteRenderer sr;

    public bool shouldRecord = true;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        interactAction = InputSystem.actions.FindAction("Interact");
    }

    private void Update()
    {
        if (isRewinding)
        {
            HandleRewind();
        }
    }
    private void FixedUpdate()
    {
        if (!isRewinding)
        {
            RecordFrame();
        }
    }
    private void RecordFrame()
    {
        if (!shouldRecord) return;

        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
        recordTimer += Time.deltaTime;
        if (recordTimer >= recordInterval)
        {
            recordTimer = 0f;

            recording.Add(new PlayerRecordingFrame
            {
                position = transform.position,
                rotation = transform.rotation,
                interactPressed = interactAction != null && interactAction.IsPressed(),
                XSpeed = anim.GetFloat("XSpeed"),
                YSpeed = anim.GetFloat("YSpeed"),
                spriteFlipX = sr.flipX
            });
        }
    }

    public void StartRewind()
    {
        isRewinding = true;
        rewindTimer = 0f;
        rewindFrameCount = recording.Count;
        gameObject.layer = LayerMask.NameToLayer("Ghost");
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    private void HandleRewind()
    {
        bool wasInteractingLastFrame = false;

        rewindTimer += Time.deltaTime;
        float progress = rewindTimer / rewindDuration;
        int frameIndex = Mathf.FloorToInt(Mathf.Lerp(rewindFrameCount - 1, 0, progress));

        if (frameIndex >= 0 && frameIndex < recording.Count)
        {
            var frame = recording[frameIndex];
            transform.position = frame.position;
            transform.rotation = frame.rotation;
            anim.SetFloat("XSpeed", frame.XSpeed);
            anim.SetFloat("YSpeed", frame.YSpeed);
            sr.flipX = frame.spriteFlipX;

            if (frame.interactPressed && !wasInteractingLastFrame)
            {
                TryRewindInteraction(frame.interactPressed);
            }
            wasInteractingLastFrame = frame.interactPressed;
        }

        if (rewindTimer >= rewindDuration)
        {
            isRewinding = false;
            if (rb != null) rb.isKinematic = false;
            ResetInteractables();
            gameObject.layer = LayerMask.NameToLayer("Player");
            OnRewindComplete?.Invoke();
        }
    }

    private void TryRewindInteraction(bool isInteracting)
    {
        if (!isInteracting) return;
        foreach(var component in FindObjectsByType<Component>(FindObjectsSortMode.None))
        {
            if (component is Interactable interactable)
            {
                float dist = Vector3.Distance(transform.position, component.transform.position);
                if (dist < interactRadius)
                {
                    if (!interactable.Pressed)
                    {
                        interactable.Press();
                        Debug.Log($"Rewinder pressed interactable: {interactable.name}");
                    }
                    else
                    {
                        interactable.Release();
                        Debug.Log($"Rewinder released interactable: {interactable.name}");
                    }

                    return;
                }
            }
        }
    }
    private void ResetInteractables()
    {
        var interactables = FindObjectsByType<Interactable>(FindObjectsSortMode.None);
        foreach (var interactable in interactables)
        {
            if (interactable.Pressed && interactable.Type == InteractableType.Switch)
            {
                interactable.Release();
            }
            if (interactable.Pressed && interactable.Type == InteractableType.Button)
            {
                interactable.Release();
            }
        }
        var boxes = FindObjectsByType<Box>(FindObjectsSortMode.None);
        foreach (var box in boxes)
        {
            box.ResetBoxPosition();
        }
    }

    public void ClearRecording()
    {
        recording.Clear();
        recordTimer = 0f;
    }

    private void OnDestroy()
    {
        recording.Clear();       
    }
}
