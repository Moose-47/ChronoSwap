using UnityEngine;

public class Door : MonoBehaviour
{
    private bool isClosed = true;
    private SpriteRenderer sr;
    private BoxCollider2D bc;
    private SoundManager sndManager;
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
        sndManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
    }
    private void Update()
    {
        if (isClosed)
        {
            sr.enabled = true;
            bc.enabled = true;
        }
        if (!isClosed)
        {
            sr.enabled = false;
            bc.enabled = false;
        }
    }
    public void ToggleDoor()
    {
        if (isClosed)
        {
            //door open audio
            sndManager.CreateSound(sndManager.doorOpenSnd);
            isClosed = false;
            return;
        }
        if (!isClosed)
        {
            //door close audio
            sndManager.CreateSound(sndManager.doorCloseSnd);
            isClosed = true;
            return;
        }
    }
}
