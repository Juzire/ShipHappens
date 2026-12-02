using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }

    [Header("Timer UI")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text finalTimeText;
    [SerializeField] private TMP_Text recordTimeText;

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Pause Settings")]
    [SerializeField] private KeyCode pauseKey = KeyCode.Escape;
    private bool isPaused = false;
    private bool isGameOverTriggered = false;

    private float elapsedTime = 0f;
    private bool isTimerRunning = false;
    private const string BestTimeKey = "BestSurvivalTime";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        elapsedTime = 0f;
        isTimerRunning = false;

        UpdateRecordUI();

        if (timerText != null)
        {
            timerText.transform.localScale = Vector3.zero;
            timerText.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }

    public void StartTimer()
    {
        isTimerRunning = true;
    }

    private void Update()
    {
        if (isTimerRunning && !isPaused)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerUI();
        }

        if (Input.GetKeyDown(pauseKey))
        {
            if (gameOverPanel == null || !gameOverPanel.activeSelf)
            {
                TogglePause();
            }
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            TimeSpan timeSpan = TimeSpan.FromSeconds(elapsedTime);
            timerText.text = timeSpan.ToString(@"mm\:ss\.ff");
        }
    }

    private void UpdateRecordUI()
    {
        if (recordTimeText != null)
        {
            float bestTime = PlayerPrefs.GetFloat(BestTimeKey, 0f);
            TimeSpan timeSpan = TimeSpan.FromSeconds(bestTime);
            recordTimeText.text = "Best: " + timeSpan.ToString(@"mm\:ss\.ff");
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (isPaused)
        {
            AudioManager.Instance?.PauseBGM();
        }
        else
        {
            AudioManager.Instance?.ResumeBGM();
        }

        if (pausePanel != null)
        {
            if (isPaused)
            {
                pausePanel.SetActive(true);
                AnimatePanelIn(pausePanel);
            }
            else
            {
                AnimatePanelOut(pausePanel, () => pausePanel.SetActive(false));
            }
        }
    }

    public void TriggerGameOver()
    {
        if (isGameOverTriggered) return;
        isGameOverTriggered = true;
        isTimerRunning = false;

        AudioManager.Instance?.StopBGM();
        AudioManager.Instance?.PlayLoseSFX();

        float currentBest = PlayerPrefs.GetFloat(BestTimeKey, 0f);
        bool isNewRecord = elapsedTime > currentBest;

        if (isNewRecord)
        {
            PlayerPrefs.SetFloat(BestTimeKey, elapsedTime);
            PlayerPrefs.Save();
        }

        if (finalTimeText != null)
        {
            TimeSpan timeSpan = TimeSpan.FromSeconds(elapsedTime);
            string recordMessage = isNewRecord ? "<color=yellow>NEW RECORD!</color>\n" : "";
            finalTimeText.text = recordMessage + "Survived:" + timeSpan.ToString(@"mm\:ss\.ff");
        }

        if (recordTimeText != null)
        {
            float displayBest = isNewRecord ? elapsedTime : currentBest;
            TimeSpan bestTimeSpan = TimeSpan.FromSeconds(displayBest);
            recordTimeText.text = "Best: " + bestTimeSpan.ToString(@"mm\:ss\.ff");
        }

        if (finalTimeText != null)
        {
            finalTimeText.transform.localScale = Vector3.zero;
            finalTimeText.transform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        if (recordTimeText != null)
        {
            recordTimeText.transform.localScale = Vector3.one;
        }

        if (finalTimeText != null && recordTimeText != null)
        {
            finalTimeText.transform.DOKill();
            finalTimeText.DOKill();
            recordTimeText.transform.DOKill();
            recordTimeText.DOKill();

            Sequence textPulseSeq = DOTween.Sequence();

            textPulseSeq.Append(DOTween.To(() => 1f, x => {
                finalTimeText.transform.localScale = Vector3.one * x;
                recordTimeText.transform.localScale = Vector3.one * x;
            }, 1.12f, 0.6f).SetEase(Ease.InOutSine));

            textPulseSeq.Join(finalTimeText.DOColor(new Color(0.85f, 0.92f, 1f), 0.6f).SetEase(Ease.InOutSine));
            textPulseSeq.Join(recordTimeText.DOColor(new Color(0.85f, 0.92f, 1f), 0.6f).SetEase(Ease.InOutSine));

            textPulseSeq.Append(DOTween.To(() => 1.12f, x => {
                finalTimeText.transform.localScale = Vector3.one * x;
                recordTimeText.transform.localScale = Vector3.one * x;
            }, 1f, 0.6f).SetEase(Ease.InOutSine));

            textPulseSeq.Join(finalTimeText.DOColor(Color.white, 0.6f).SetEase(Ease.InOutSine));
            textPulseSeq.Join(recordTimeText.DOColor(Color.white, 0.6f).SetEase(Ease.InOutSine));

            textPulseSeq.SetLoops(-1).SetUpdate(true);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            AnimatePanelIn(gameOverPanel);
        }
        Time.timeScale = 0f;
    }

    public void TriggerLose()
    {
        TriggerGameOver();
    }

    private void AnimatePanelIn(GameObject panel)
    {
        panel.transform.localScale = Vector3.zero;

        if (panel.TryGetComponent<CanvasGroup>(out var canvasGroup))
        {
            canvasGroup.alpha = 0f;
            canvasGroup.DOFade(1f, 0.3f).SetUpdate(true).SetLink(panel);
        }

        panel.transform.DOScale(Vector3.one, 0.35f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .SetLink(panel);

        Button[] panelButtons = panel.GetComponentsInChildren<Button>(true);
        foreach (var btn in panelButtons)
        {
            btn.transform.localScale = Vector3.one;

            btn.transform.DOScale(Vector3.one * 1.06f, 0.6f)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine)
                .SetUpdate(true)
                .SetLink(btn.gameObject);

            if (btn.TryGetComponent<Image>(out var btnImage))
            {
                btnImage.DOColor(new Color(0.85f, 0.92f, 1f), 0.6f)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetEase(Ease.InOutSine)
                    .SetUpdate(true)
                    .SetLink(btn.gameObject);
            }
        }

        Image[] panelImages = panel.GetComponentsInChildren<Image>(true);
        foreach (var img in panelImages)
        {
            if (img.gameObject == panel) continue;

            img.transform.localScale = Vector3.one;
            img.transform.DOScale(Vector3.one * 1.05f, 0.7f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true)
                .SetLink(img.gameObject);
        }
    }

    private void AnimatePanelOut(GameObject panel, TweenCallback onCompleteCallback)
    {
        if (panel.TryGetComponent<CanvasGroup>(out var canvasGroup))
        {
            canvasGroup.DOFade(0f, 0.2f).SetUpdate(true).SetLink(panel);
        }

        panel.transform.DOScale(Vector3.zero, 0.2f)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .SetLink(panel)
            .OnComplete(onCompleteCallback);
    }

    public void OnContinueClicked()
    {
        AudioManager.Instance?.PlayButtonSFX();
        TogglePause();
    }

    public void OnPlayAgainClicked()
    {
        AudioManager.Instance?.PlayButtonSFX();
        AudioManager.Instance?.StopBGM();

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);

        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnMainMenuClicked(string mainMenuSceneName = "TitleScreen")
    {
        AudioManager.Instance?.PlayButtonSFX();
        AudioManager.Instance?.StopBGM();

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);

        Time.timeScale = 1f;

        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            mainMenuSceneName = "TitleScreen";
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void OnExitClicked()
    {
        AudioManager.Instance?.PlayButtonSFX();
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}