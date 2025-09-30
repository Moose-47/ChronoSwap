using UnityEngine;
using UnityEngine.UIElements;

public class Box : MonoBehaviour
{
    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.position;
    }

    public void ResetBoxPosition()
    {
        transform.position = startPos;
    }
}
