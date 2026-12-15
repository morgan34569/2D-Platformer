using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
public class GameFlowManager : MonoBehaviour
{
    [SerializeField] private float timeLimit = 180f;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private int startingLives = 3;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject clearPanel;
    [SerializeField] private string nextSceneName;

    private static bool carryProgress;
    private static int carriedScore;
    private static int carriedLives;
    private static int carriedCoins;

    private float timeRemaining;
    private int score;
    private int lives;
    private int coins;
    public int Coins => coins;
    private bool gameEnded;
    [SerializeField] private LevelResultView clearResultView;
    [SerializeField] private LevelResultView gameOverResultView;
    [SerializeField, Min(1)] private int oneStarScore = 500;
    [SerializeField, Min(1)] private int twoStarScore = 1000;
    [SerializeField, Min(1)] private int threeStarScore = 1500;
    private int stageStartScore;
    private bool levelCleared;
    private bool sceneLoading;
    public int Score => score;
    public int Lives => lives;
    public int StageScore => Mathf.Max(0, score - stageStartScore);
    public bool IsGameEnded => gameEnded;
    public int EarnedStars => StarsForScore(StageScore);
    public int StarsForScore(int points) => points >= threeStarScore ? 3 : points >= twoStarScore ? 2 : points >= oneStarScore ? 1 : 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSavedProgress()
    {
        carryProgress = false;
        carriedScore = 0;
        carriedLives = 0;
        carriedCoins = 0;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        timeRemaining = timeLimit;
        score = carryProgress ? carriedScore : 0;
        lives = carryProgress ? carriedLives : Mathf.Max(1, startingLives);
        coins = carryProgress ? carriedCoins : 0;
        carryProgress = false;
        stageStartScore = score;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (clearPanel != null) clearPanel.SetActive(false);

        UpdateTimerText();
        UpdateScoreText();
        UpdateLivesText();
        UpdateCoinsText();
        ConfigureExitButton();
    }

    private void ConfigureExitButton()
    {
        var exitButtonObject = GameObject.Find("ExitButton");
        if (exitButtonObject == null)
        {
            Canvas targetCanvas = null;
            foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (targetCanvas == null || canvas.sortingOrder < targetCanvas.sortingOrder)
                    targetCanvas = canvas;
            }

            if (targetCanvas == null)
            {
                Debug.LogWarning("Could not create the Exit button because this scene has no active Canvas.");
                return;
            }

            exitButtonObject = new GameObject("ExitButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            exitButtonObject.transform.SetParent(targetCanvas.transform, false);
        }

        var rect = exitButtonObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-24f, -24f);
        rect.sizeDelta = new Vector2(150f, 44f);

        var background = exitButtonObject.GetComponent<Image>();
        if (background == null) background = exitButtonObject.AddComponent<Image>();
        background.sprite = null;
        background.type = Image.Type.Simple;
        background.color = Color.white;
        background.raycastTarget = true;

        var exitButton = exitButtonObject.GetComponent<Button>();
        if (exitButton == null) exitButton = exitButtonObject.AddComponent<Button>();
        exitButton.targetGraphic = background;
        exitButton.transition = Selectable.Transition.ColorTint;
        var colors = exitButton.colors;
        colors.normalColor = new Color(.62f, .16f, .2f, .96f);
        colors.highlightedColor = new Color(.78f, .24f, .27f, 1f);
        colors.pressedColor = new Color(.42f, .1f, .13f, 1f);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color(.38f, .38f, .38f, .5f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = .1f;
        exitButton.colors = colors;

        var label = exitButtonObject.GetComponentInChildren<TMP_Text>(true);
        if (label == null)
        {
            var labelObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(exitButtonObject.transform, false);
            label = labelObject.GetComponent<TextMeshProUGUI>();
        }

        var labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        var font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (font != null) label.font = font;
        label.text = "EXIT";
        label.fontSize = 20f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;

        exitButton.onClick.RemoveListener(QuitGame);
        exitButton.onClick.AddListener(QuitGame);
    }
    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    private void Update()
    {
        if (gameEnded) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateTimerText();
            GameOver();
            return;
        }

        UpdateTimerText();
    }

    // AI-assisted implementation; coin count is independent of enemy/bonus score.
    public void CollectCoin(int scoreValue)
    {
        if (gameEnded) return;
        coins++;
        GameAudio.Play(GameSound.Coin);
        AddScore(scoreValue);
        UpdateCoinsText();
    }
    private void UpdateCoinsText()
    {
        if (coinText != null) coinText.text = $"× {coins:00}";
    }

    public void AddScore(int amount)
    {
        if (gameEnded || amount <= 0) return;
        score += amount;
        UpdateScoreText();
    }

    public void AddLife(int amount)
    {
        if (gameEnded || amount <= 0) return;
        lives = Mathf.Min(99, lives + amount);
        UpdateLivesText();
    }

    public bool TryLoseLife()
    {
        if (gameEnded) return false;

        lives = Mathf.Max(0, lives - 1);
        UpdateLivesText();
        if (lives == 0)
        {
            GameOver();
            return false;
        }

        return true;
    }

    private void UpdateLivesText()
    {
        if (livesText != null) livesText.text = $"× {lives}";
    }

    private void UpdateScoreText()
    {
        if (scoreText != null) scoreText.text = $"Score  {score:000000}";
    }

    private void UpdateTimerText()
    {
        if (timerText == null) return;
        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        timerText.text = $"Time  {totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    public void GameOver()
    {
        if (gameEnded) return;
        levelCleared = false;
        GameAudio.Play(GameSound.GameOver);
        EndGame(gameOverPanel);
        if (gameOverResultView != null)
            gameOverResultView.Show(false, false, 0, StageScore, score, threeStarScore);
    }

    public void CompleteLevel()
    {
        if (gameEnded) return;
        levelCleared = true;
        GameAudio.Play(GameSound.LevelClear);
        EndGame(clearPanel);
        if (clearResultView != null)
            clearResultView.Show(true, string.IsNullOrEmpty(nextSceneName), EarnedStars, StageScore, score, threeStarScore);
    }

    // Progress is committed only by the result-screen button, never by entering the goal.
    public void NextStage()
    {
        if (!gameEnded || !levelCleared || sceneLoading || string.IsNullOrEmpty(nextSceneName)) return;
        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError($"Next stage '{nextSceneName}' is not in Build Profiles.");
            return;
        }
        sceneLoading = true;
        carriedScore = score;
        carriedLives = lives;
        carriedCoins = coins;
        carryProgress = true;
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.Selection.activeObject = null;
#endif
        SceneManager.LoadScene(nextSceneName);
    }

    private void EndGame(GameObject resultPanel)
    {
        gameEnded = true;
        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (clearPanel != null) clearPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(true);
    }

    public void RestartLevel()
    {
        if (sceneLoading) return;
        sceneLoading = true;
#if UNITY_EDITOR
        // 장면 재로딩 직후 Inspector가 파괴된 UI Image를 미리 보지 않도록 한다.
        UnityEditor.Selection.activeObject = null;
#endif
        ResetSavedProgress();
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }
}
