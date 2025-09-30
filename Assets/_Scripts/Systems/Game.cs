using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game : PersistentSingleton<Game>
{
    public PlayerController Player => FindAnyObjectByType<PlayerController>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void OnLoad()
    {
        if (SceneManager.GetActiveScene().name != "Boot")
            SceneManager.LoadScene("Boot", LoadSceneMode.Additive);
        else
            SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
