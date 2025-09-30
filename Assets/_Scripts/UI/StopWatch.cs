using UnityEngine;

public class StopWatch : MonoBehaviour
{
    public LoopManager lm;
    public bool clockwise = true;

    public float initialOffset = 180f;
    private void Update()
    {
        if (lm == null) return;

        float ratio = Mathf.Clamp01(lm.loopTimer / lm.loopDuration);
        float angle = ratio * 360f;

        float finalAngle = clockwise ? -angle : angle;
        finalAngle += initialOffset;

        transform.localRotation = Quaternion.Euler(0f, 0f, finalAngle);
    }
}
