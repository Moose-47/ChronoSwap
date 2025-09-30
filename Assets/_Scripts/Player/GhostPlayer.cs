
using System.Collections.Generic;
using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class GhostPlayer : MonoBehaviour
{
    public List<PlayerRecordingFrame> recording;
    private float playbackInterval = 0.02f;

    public float playbackElapsedTime = 0f;

    private bool isPlaying = false;
    public bool isRewinding = false;

    [SerializeField] private float rewindDuration = 3f;
    private float rewindTimer = 0f;
    private int rewindFrameCount = 0;

    [SerializeField] private float interactRadius = 5f;

    private bool wasInteractingLastFrame = false;

    private Rigidbody rb;
    private Animator anim;
    private SpriteRenderer sr;

    public void Initialize()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }

        SetGhostLayerCollision();
    }

    public void SetPlaybackElapsedTime(float elapsed)
    {
        playbackElapsedTime = elapsed;
        isPlaying = true;
    }

    private void LateUpdate()
    {
        if (isRewinding)
        {
            HandleRewind();
            return;
        }

        if (!isPlaying || recording == null || recording.Count < 2) return;


        int baseFrame = Mathf.FloorToInt(playbackElapsedTime / playbackInterval);

        if (baseFrame >= recording.Count - 1)
        {
            isPlaying = false;
            baseFrame = recording.Count - 2;
            playbackElapsedTime = baseFrame * playbackInterval;
        }

        float t = (playbackElapsedTime - (baseFrame * playbackInterval)) / playbackInterval;

        var frameA = recording[baseFrame];
        var frameB = recording[baseFrame + 1];

        transform.position = Vector3.Lerp(frameA.position, frameB.position, t);
        transform.rotation = Quaternion.Lerp(frameA.rotation, frameB.rotation, t);

        float xSpeed = Mathf.Lerp(frameA.XSpeed, frameB.XSpeed, t);
        float ySpeed = Mathf.Lerp(frameA.YSpeed, frameB.YSpeed, t);

        anim.SetFloat("XSpeed", xSpeed);
        anim.SetFloat("YSpeed", ySpeed);

        sr.flipX = (t < 0.5f) ? frameA.spriteFlipX : frameB.spriteFlipX;


        if (frameB.interactPressed && !wasInteractingLastFrame) TryInteract();

        wasInteractingLastFrame = frameB.interactPressed;
        
    }

    public void StartRewind()
    {
        isRewinding = true;
        isPlaying = false;
        rewindTimer = 0f;
        rewindFrameCount = recording.Count;
    }
    public void BeginGhostPlayBack()
    {
        if (recording != null && recording.Count > 0)
        {
            isPlaying = true;
            isRewinding = false;
            playbackElapsedTime = 0;

            transform.position = recording[0].position;
            transform.rotation = recording[0].rotation;

            anim.SetFloat("XSpeed", recording[0].XSpeed);
            anim.SetFloat("YSpeed", recording[0].YSpeed);
            sr.flipX = recording[0].spriteFlipX;
        }
    }
    private void HandleRewind()
    {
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
                TryInteract();
            }
            wasInteractingLastFrame = frame.interactPressed;
        }

        if (rewindTimer >= rewindDuration)
        {
            OnRewindComplete();
        }
    }

    private void OnRewindComplete()
    {
        isRewinding = false;
        playbackElapsedTime = 0;
        isPlaying = true;
        wasInteractingLastFrame = false;

        transform.position = recording[0].position;
        transform.rotation = recording[0].rotation;
        anim.SetFloat("XSpeed", recording[0].XSpeed);
        anim.SetFloat("YSpeed", recording[0].YSpeed);
        sr.flipX = recording[0].spriteFlipX;
    }
    private void TryInteract()
    {
        Debug.Log("Ghost trying to interact");
        foreach (var component in FindObjectsByType<Component>(FindObjectsSortMode.None))
        {
            if (component is Interactable interactable)
            {
                float dist = Vector3.Distance(transform.position, component.transform.position);
                if (dist < interactRadius && !interactable.Pressed)
                {
                    interactable.Press();
                    Debug.Log($"Ghost pressed interactable: {interactable.gameObject.name}");
                    return;
                }
                else if (dist < interactRadius && interactable.Pressed)
                {
                    interactable.Release();
                    Debug.Log($"Ghost released interactable: {interactable.gameObject.name}");
                    return;
                }
            }
        }
    }

    private void SetGhostLayerCollision()
    {
        int ghostLayer = LayerMask.NameToLayer("Ghost");
        int playerLayer = LayerMask.NameToLayer("Player");

        Physics.IgnoreLayerCollision(ghostLayer, playerLayer, true);
        Physics.IgnoreLayerCollision(ghostLayer, ghostLayer, true);
    }

    private void OnDestroy()
    {
        recording.Clear();
    }
}
