using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CanvasController : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject settingsMenu;

    public Button returnToGameBtn;
    public Button restartBtn;
    public Button settingsBtn;
    public Button backBtn;
    public Button quitGame;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        returnToGameBtn.onClick.AddListener(ReturnToGame);
        restartBtn.onClick.AddListener(RestartLevel);
        settingsBtn.onClick.AddListener(SettingsMenu);
        backBtn.onClick.AddListener(PauseMenu);  
        quitGame.onClick.AddListener(QuitGame);
       
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseMenu();
        }
    }
    private void PauseMenu()
    {
        Time.timeScale = 0.0f; 
        pauseMenu.SetActive(true);
        settingsMenu.SetActive(false);
        
    }
    private void SettingsMenu()
    {
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }
    private void ReturnToGame()
    {
        Time.timeScale = 1.0f;
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(false);
    }
    private void RestartLevel()
    {
        Time.timeScale = 1.0f;
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(false);
        var loop = FindAnyObjectByType<LoopManager>();
        loop.ResetLevel();
    }
    private void QuitGame()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("MainMenu");
    }
}
