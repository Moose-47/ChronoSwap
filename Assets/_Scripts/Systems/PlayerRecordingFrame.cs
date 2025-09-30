using UnityEngine;

[System.Serializable]
public class PlayerRecordingFrame
{
    public Vector3 position;
    public Quaternion rotation;
    public bool interactPressed;

    public float XSpeed;
    public float YSpeed;

    public bool spriteFlipX;
}
