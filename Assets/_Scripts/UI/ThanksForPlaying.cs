using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ThanksForPlaying : MonoBehaviour
{
    public Button returnBtn;

    void Start()
    {
        if (returnBtn) returnBtn.onClick.AddListener(()=> SceneManager.LoadScene("MainMenu"));
    }


}
