using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    private Transform currentTarget;

    public GameObject creditsPannel;
    public GameObject settingsPannel;
    public GameObject menuPannel;
    public GameObject ControlsPannel;

    private SoundManager sndManager;

    public Button playBtn;
    public Button settingBtn;
    public Button creditsBtn;
    public Button quitBtn;
    public Button backToMainbtn;
    public Button backToMenubtn;
    public Button Ctrlplaybtn;

    public Animator anim;
    public float rotateSpeed = 5f;
    public Transform pointer;
    public float pointerOffset;

    private void Awake() {
        sndManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ButtonHoverTracker.OnHover += SetPointerTarget;

        playBtn.onClick.AddListener(() => StartCoroutine(PlayAnimation(TutorialMenu, "Play")));
        quitBtn.onClick.AddListener(() => StartCoroutine(PlayAnimation(QuitGame, "Quit")));

        settingBtn.onClick.AddListener(() => StartCoroutine(PlayAnimation(SettingsFlip, "Settings")));
        creditsBtn.onClick.AddListener(() => StartCoroutine(PlayAnimation(CreditsFlip, "Credits")));
        backToMainbtn.onClick.AddListener(BackToMain);
        backToMenubtn.onClick.AddListener(BackToMain);
        Ctrlplaybtn.onClick.AddListener(() => SceneManager.LoadScene("Level 1"));


    }
    private void OnDestroy()
    {
        ButtonHoverTracker.OnHover -= SetPointerTarget;
    }
    private void SetPointerTarget(Transform target)
    {
        currentTarget = target;
    }
    // Update is called once per frame
    void Update()
    {
        if (currentTarget != null)
        {
            Vector3 dir = currentTarget.position - pointer.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + pointerOffset;
            Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
            pointer.rotation = Quaternion.Lerp(pointer.rotation, targetRotation, Time.deltaTime * rotateSpeed);
        }
    }

    private void SettingsFlip()
    {
        menuPannel.SetActive(false);
        creditsPannel.SetActive(false);
        settingsPannel.SetActive(true);
    }
    private void CreditsFlip()
    {
        creditsPannel.SetActive(true);
        settingsPannel.SetActive(false);
        menuPannel.SetActive(false);
    }
    private void BackToMain()
    {
        creditsPannel.SetActive(false);
        settingsPannel.SetActive(false);
        menuPannel.SetActive(true);
    }
    private void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        EditorApplication.isPlaying = false;
        #endif
    }
    private void TutorialMenu()
    {
        ControlsPannel.SetActive(true);
        creditsPannel.SetActive(false);
        settingsPannel.SetActive(false);
        menuPannel.SetActive(false);

    }

    private IEnumerator PlayAnimation(System.Action callback, string animationName)
    {
        if (anim != null)
        {
            anim.Play(animationName);
            //Stopwatch click audio here
            sndManager.CreateSound(sndManager.watchSnd);
            yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).IsName(animationName));
            yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);
        }

        callback?.Invoke();
    }
}
