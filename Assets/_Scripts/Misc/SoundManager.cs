using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public GameObject buttonSnd;
    public GameObject switchSnd;
    public GameObject plateSnd;
    public GameObject rewindSnd;
    public GameObject doorOpenSnd;
    public GameObject doorCloseSnd;
    public GameObject watchSnd;

    public void CreateSound(GameObject sound) {
        Debug.Log(sound.name);
        Instantiate(sound);
    }
}
