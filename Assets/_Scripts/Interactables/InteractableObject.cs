
using System.Collections.Generic;
using UnityEngine;

public enum InteractableTarget
{
    Mirror, Laser, Door
}

public class InteractableObject : Interactable
{
    public InteractableTarget target;
    public GameObject targetObject;

    public Sprite onSprite;
    public Sprite offSprite;
    private SpriteRenderer sr;
    public bool autoOff = false;
    public HashSet<GameObject> pressingObjs = new();
    private SoundManager sndManager;
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sndManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
    }

    protected void Update()
    {
        if (autoOff && pressingObjs.Count == 0)
            Release();
    }

    public override void Press()
    {
        if (Pressed) return;

        base.Press();
        HandleInteractableType(true);
        UpdateSprite(true);
    }
    public override void Release()
    {
        if (!Pressed) return;

        base.Release();
        HandleInteractableType(false);
        UpdateSprite(false);
    }

    private void HandleInteractableType(bool isPressed)
    {
        switch (Type)
        {
            case InteractableType.Button:
                //button press audio
                sndManager.CreateSound(sndManager.buttonSnd);
                HandleButton(isPressed);
                break;

            case InteractableType.Switch:
                //switch flip audio
                sndManager.CreateSound(sndManager.switchSnd);
                HandleSwitch(isPressed);
                break;

            case InteractableType.Plate:
                //plate depression audio
                sndManager.CreateSound(sndManager.plateSnd);
                HandlePlate(isPressed);
                break;
        }
    }

    private void HandleSwitch(bool isPressed)
    {
        if (targetObject == null)
        {
            Debug.LogWarning("Target object is not assigned");
            return;
        }

        switch (target)
        {
            case InteractableTarget.Mirror:
                var mirror = targetObject.GetComponent<Mirror>();
                if (mirror != null)
                    mirror.ToggleRotation();
                else
                    Debug.LogWarning("Target object does not have Mirror component.");
                break;

            case InteractableTarget.Laser:
                var laser = targetObject.GetComponent<LaserEmitter>();
                if (laser != null)
                    laser.ToggleLaser();
                else
                    Debug.LogWarning("Target object does not have a LaserEmitter component.");
                break;

            case InteractableTarget.Door:
                var door = targetObject.GetComponent<Door>();
                if (door != null)
                    door.ToggleDoor();
                else
                    Debug.LogWarning("Target object does not have a Door component.");
                break;
        }
    }
    private void HandleButton(bool isPressed)
    {
        if (targetObject == null)
        {
            Debug.LogWarning("Target object is not assigned");
            return;
        }

        switch (target)
        {
            case InteractableTarget.Mirror:
                var mirror = targetObject.GetComponent<Mirror>();
                if (mirror != null)
                    mirror.ToggleRotation();
                else
                    Debug.LogWarning("Target object does not have Mirror component.");
                break;

            case InteractableTarget.Laser:
                var laser = targetObject.GetComponent<LaserEmitter>();
                if (laser != null)
                    laser.ToggleLaser();
                else
                    Debug.LogWarning("Target object does not have a LaserEmitter component.");
                break;

            case InteractableTarget.Door:
                var door = targetObject.GetComponent<Door>();
                if (door != null)
                    door.ToggleDoor();
                else
                    Debug.LogWarning("Target object does not have a Door component.");
                break;
        }
    }

    private void HandlePlate(bool isPressed)
    {
        if (targetObject == null)
        {
            Debug.LogWarning("Target object is not assigned");
            return;
        }

        switch (target)
        {
            case InteractableTarget.Mirror:
                var mirror = targetObject.GetComponent<Mirror>();
                if (mirror != null)
                    mirror.ToggleRotation();
                else
                    Debug.LogWarning("Target object does not have Mirror component.");
                break;

            case InteractableTarget.Laser:
                var laser = targetObject.GetComponent<LaserEmitter>();
                if (laser != null)
                    laser.ToggleLaser();
                else
                    Debug.LogWarning("Target object does not have a LaserEmitter component.");
                break;

            case InteractableTarget.Door:
                var door = targetObject.GetComponent<Door>();
                if (door != null)
                    door.ToggleDoor();
                else
                    Debug.LogWarning("Target object does not have a Door component.");
                break;
        }
    }

    private void UpdateSprite(bool isPressed)
    {
        if (sr == null || onSprite == null || offSprite == null) return;
        sr.sprite = isPressed ? onSprite : offSprite;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ghost") || collision.CompareTag("Player"))
        {
            if (Type == InteractableType.Plate && !Pressed)
            {
                Debug.Log("PlatePressed");
                Press();
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ghost") || collision.CompareTag("Player"))
        {
            if (Type == InteractableType.Plate)
            {
                Debug.Log("PlateReleased");
                Release();
            }
        }
    }
}
