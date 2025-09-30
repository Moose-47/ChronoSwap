using UnityEngine;

public class Mirror : MonoBehaviour
{
    public float rotationAngle = 45f;
    public float defaultAngle = -45f;
    private bool rotated = false;

    public void ToggleRotation()
    {
        float targetAngle = rotated ? defaultAngle : rotationAngle;
        transform.rotation = Quaternion.Euler(0f, 0f, targetAngle);
        rotated = !rotated;
    }
}
