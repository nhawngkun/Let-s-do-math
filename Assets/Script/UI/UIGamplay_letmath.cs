using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIGameplay_letmath : UICanvas
{
    [Header("Buttons")]
    public Button backButton;
    public Button resetButton;
    public Button undoButton;

    [Header("Mobile Control Buttons")]
    public Button upButton;
    public Button downButton;
    public Button leftButton;
    public Button rightButton;

    [Header("Level Info Display")]
    public TextMeshProUGUI levelNumberText;
    public TextMeshProUGUI levelNameText;
    public TextMeshProUGUI timerText;

    void Start()
    {
        if (backButton != null)
        {
            backButton.onClick.AddListener(OnBackButtonClicked);
        }

        if (resetButton != null)
        {
            resetButton.onClick.AddListener(OnResetButtonClicked);
        }

        if (undoButton != null)
        {
            undoButton.onClick.AddListener(OnUndoButtonClicked);
        }

        // Gán sự kiện cho 4 nút di chuyển
        if (upButton != null)
        {
            upButton.onClick.AddListener(() => OnDirectionButtonClicked(Vector2Int.up));
        }

        if (downButton != null)
        {
            downButton.onClick.AddListener(() => OnDirectionButtonClicked(Vector2Int.down));
        }

        if (leftButton != null)
        {
            leftButton.onClick.AddListener(() => OnDirectionButtonClicked(Vector2Int.left));
        }

        if (rightButton != null)
        {
            rightButton.onClick.AddListener(() => OnDirectionButtonClicked(Vector2Int.right));
        }
    }

    void OnEnable()
    {
        UpdateLevelInfo();
    }

    void Update()
    {
        UpdateTimer();
    }

    public void RefreshLevelInfo()
    {
        UpdateLevelInfo();
    }

    private void UpdateLevelInfo()
    {
        if (GameManager.Instance == null) return;

        int currentLevel = GameManager.Instance.GetCurrentLevelNumber();
        if (currentLevel < 0) return;

        LevelInfo levelInfo = GameManager.Instance.GetLevelsConfig().GetLevel(currentLevel);
        if (levelInfo != null)
        {
            if (levelNumberText != null)
            {
                levelNumberText.text = $"Level {levelInfo.levelNumber}";
            }

            if (levelNameText != null)
            {
                levelNameText.text = levelInfo.levelName;
            }
        }
    }

    private void UpdateTimer()
    {
        if (GameManager.Instance == null || timerText == null) return;

        if (GameManager.Instance.HasTimeLimit())
        {
            timerText.gameObject.SetActive(true);
            timerText.text = GameManager.Instance.GetFormattedTime();

            // Đổi màu khi sắp hết giờ (dưới 10 giây)
            if (GameManager.Instance.GetTimeRemaining() <= 10f)
            {
                timerText.color = Color.red;
            }
            else
            {
                timerText.color = Color.white;
            }
        }
        else
        {
            if (timerText != null)
            {
                timerText.gameObject.SetActive(false);
            }
        }
    }

    private void OnBackButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.BackToLevelSelect();
        }SoundManager.Instance.PlayVFXSound(3);
    }

    private void OnResetButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetCurrentLevel();
        }SoundManager.Instance.PlayVFXSound(3);
    }

    private void OnUndoButtonClicked()
    {
        SoundManager.Instance.PlayVFXSound(3);
        GridManager gridManager = FindObjectOfType<GridManager>();
        if (gridManager != null)
        {
            gridManager.PerformUndo();
            
        }
        else
        {
            Debug.LogWarning("GridManager not found in scene!");
        }
    }

    private void OnDirectionButtonClicked(Vector2Int direction)
    {
        PlayerGridController[] players = FindObjectsOfType<PlayerGridController>();

        if (players.Length == 0)
        {
            Debug.LogWarning("No player found in scene!");
            return;
        }

        foreach (PlayerGridController player in players)
        {
            player.OnMobileInput(direction);
            SoundManager.Instance.PlayVFXSound(3);
        }
    }
}