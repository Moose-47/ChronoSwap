using UnityEngine;

public class Rewinder : MonoBehaviour
{
    public LoopManager lm;
    public GameObject rewindPanel;
    public RectTransform hand;
    public GameObject hudPanel;

    private void Start()
    {
        rewindPanel.SetActive(false);
    }

    private void Update()
    {
        if (lm == null) return;

        var playerRecorder = lm.player.GetComponent<PlayerRecorder>();
        if (playerRecorder == null) return;

        if (playerRecorder.isRewinding)
        {
            if (hudPanel != null) hudPanel.SetActive(false);
            if (!rewindPanel.activeSelf)
                rewindPanel.SetActive(true);

            float ratio = Mathf.Clamp01(playerRecorder.rewindTimer / playerRecorder.rewindDuration);
            float angle = ratio * 360f;
            angle += 180f;

            hand.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
        else
        {
            if (hudPanel != null) hudPanel.SetActive(true);
            if (rewindPanel.activeSelf)
                rewindPanel.SetActive(false);
        }
    }
}
