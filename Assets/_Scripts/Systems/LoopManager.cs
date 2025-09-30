using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoopManager : MonoBehaviour
{
    public float loopDuration = 30f;
    public float loopTimer = 0f;
    public Transform levelStart;
    public GameObject player;
    public GameObject ghostPrefab;
    private SoundManager sndManager;
    private PlayerRecorder playerRecorder;

    public int maxGhosts = 2;
    private List<List<PlayerRecordingFrame>> ghostRecordings = new();
    private List<GameObject> activeGhosts = new();

    private bool loopActive = true;

    private void Start()
    {
        playerRecorder = player.GetComponent<PlayerRecorder>();
        sndManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
        loopTimer = 0f;
    }

    private void Update()
    {
        if (!loopActive) return;

        loopTimer += Time.deltaTime;

        float playbackTime = Mathf.Min(loopTimer, loopDuration);

        foreach (var ghost in activeGhosts)
        {
            var ghostScript = ghost.GetComponent<GhostPlayer>();
            if (ghostScript != null)
            {
                ghostScript.SetPlaybackElapsedTime(playbackTime);
            }
        }

        if (loopTimer > loopDuration)
        {
            if (activeGhosts.Count == maxGhosts)
            {
                ResetLevel();
                loopActive = false;
                return;
            }
            sndManager.CreateSound(sndManager.rewindSnd);
            loopActive = false;
            StartCoroutine(HandleLoopTransition());
        }
    }

    private IEnumerator HandleLoopTransition()
    {
        playerRecorder.shouldRecord = false;

        playerRecorder.StartRewind();

        foreach (var ghosts in activeGhosts)
        {
            var ghostScripts = ghosts.GetComponent<GhostPlayer>();
            ghostScripts.StartRewind();
        }

        yield return new WaitUntil(() => 
            !playerRecorder.isRewinding &&
            activeGhosts.TrueForAll(g => !g.GetComponent<GhostPlayer>().isRewinding));


        var oldRecording = new List<PlayerRecordingFrame>(playerRecorder.recording);

        GameObject ghost = Instantiate(ghostPrefab, levelStart.position, Quaternion.identity);
        var ghostScript = ghost.GetComponent<GhostPlayer>();

        ghostScript.Initialize();
        ghostScript.recording = oldRecording;
        ghostScript.BeginGhostPlayBack();

        activeGhosts.Add(ghost);
        ghostRecordings.Add(oldRecording);

        player.transform.position = levelStart.position;
        playerRecorder.ClearRecording();

        loopTimer = 0f;
        loopActive = true;

        playerRecorder.shouldRecord = activeGhosts.Count < maxGhosts;
    }

    public void ResetLevel()
    {
        foreach (GameObject ghost in activeGhosts)
        {
            Destroy(ghost);
        }
        
        activeGhosts.Clear();
        ghostRecordings.Clear();

        playerRecorder.ClearRecording();
        loopTimer = 0f;
        loopActive = true;
        playerRecorder.shouldRecord = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        activeGhosts.Clear();
        ghostRecordings.Clear();
    }
}
