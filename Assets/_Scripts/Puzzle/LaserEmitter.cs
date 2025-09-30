using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(LineRenderer))]
public class LaserEmitter : MonoBehaviour
{
    public Transform firePoint;
    public float laserLength = 20f;
    public LayerMask reflectLayer;
    public LayerMask triggerLayer;
    public LayerMask stopLayer;
    [SerializeField] private bool isActive = false;

    private LineRenderer lineRenderer;
    public int segmentCount = 20;
    public float waveAmplitude = 0.05f;
    public float waveFrequency = 8f;

    public Vector2 direction = Vector2.right;
    public HashSet<InteractableObject> objsPressing = new();
    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 0;
    }

    private void Update()
    {
        if (!isActive)
        {
            lineRenderer.enabled = false;
            return;
        }

        lineRenderer.enabled = true;
        FireLaser();
    }

    private void FireLaser()
    {
        Vector2 origin = firePoint.position;
        Vector2 currentDirection = direction.normalized;
        float remainingLength = laserLength;

        List<Vector3> points = new List<Vector3> { origin };

        int maxBounces = 10;
        int bounceCount = 0;

        var tempSet = new HashSet<InteractableObject>();

        while (remainingLength > 0 && bounceCount < maxBounces)
        {
            RaycastHit2D hit = Physics2D.Raycast(origin, currentDirection, remainingLength, reflectLayer | triggerLayer | stopLayer);

            if (hit.collider != null)
            {
                points.Add(hit.point);

                if (hit.collider.CompareTag("Mirror"))
                {
                    //Reflect the direction using 2D Vector reflect
                    currentDirection = Vector2.Reflect(currentDirection, hit.normal);
                    origin = hit.point + currentDirection * 0.01f;
                    remainingLength -= Vector2.Distance(points[points.Count - 2], hit.point);
                    bounceCount++;
                }
                else if (((1 << hit.collider.gameObject.layer) & triggerLayer) != 0)
                {
                    var interactable = hit.collider.GetComponent<InteractableObject>();
                    if (interactable == null) continue;
                    interactable.Press();
                    interactable.pressingObjs.Add(gameObject);
                    tempSet.Add(interactable);
                    break;
                }
                else
                {
                    GameObject hitObject = hit.collider.gameObject;

                    if (hitObject.layer == LayerMask.NameToLayer("Wall"))
                    {
                        break;
                    }
                    else if (hitObject.CompareTag("Player") && hitObject.layer == LayerMask.NameToLayer("Player"))
                    {
                        var recorder = hitObject.GetComponent<PlayerRecorder>();
                        if (recorder != null && !recorder.isRewinding)
                        { 
                            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }
            else
            {
                //No hit, go full remaining length in current direction
                points.Add(origin + currentDirection * remainingLength);
                break;
            }
        }

        foreach (InteractableObject io in objsPressing)
        {
            if (!tempSet.Contains(io))
            {
                io.pressingObjs.Remove(gameObject);
            }
        }

        foreach (InteractableObject io in tempSet)
        {
            if (!objsPressing.Contains(io))
            {
                objsPressing.Add(io);
            }
        }

        ApplyWavyLine(points);
    }

    private void ApplyWavyLine(List<Vector3> points)
    {
        List<Vector3> wavyPoints = new();

        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector3 start = points[i];
            Vector3 end = points[i + 1];
            Vector3 segmentDir = (end - start).normalized;
            float segmentLength = Vector3.Distance(start, end);

            for (int j = 0; j < segmentCount; j++)
            {
                float t = j / (float)(segmentCount - 1);
                Vector3 basePos = Vector3.Lerp(start, end, t);

                Vector3 perp = Vector3.Cross(segmentDir, Vector3.forward);
                float wave = Mathf.Sin((Time.time * 10f + t * waveFrequency) * Mathf.PI * 2f) * waveAmplitude;
                basePos += perp * wave;

                wavyPoints.Add(basePos);
            }
        }

        lineRenderer.positionCount = wavyPoints.Count;
        lineRenderer.SetPositions(wavyPoints.ToArray());
    }

    public void ToggleLaser()
    {
        if (!isActive)
        {
            isActive = true;
            return;
        }

        if (isActive)
        {
            isActive = false;
            foreach (InteractableObject io in objsPressing)
            {
                io.pressingObjs.Remove(gameObject);
            }
            objsPressing.Clear();
            return;
        }
    }
}
