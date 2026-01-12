using UnityEngine;
using DG.Tweening;

public class GameManager : Singleton<GameManager>
{
    [Header("=== LEVELS CONFIG ===")]
    public LevelsConfig levelsConfig;

    [Header("=== UI REFERENCES ===")]
    public UIChooseLevel_letmath uiChooseLevel;
    public UIGameplay_letmath uiGameplay;
    public UIWin_letmath uiWin;
    public UILoss_letmath uiLoss;

    [Header("=== CURRENT STATE ===")]
    private int currentLevelNumber = -1;
    private GameObject currentLevelInstance;

    [Header("=== VFX ===")]
    public GameObject winVFXPrefab; // Kéo prefab particle vào đây

    [Header("=== TIMER ===")]
    private float timeRemaining;
    private float timeLimit;
    private bool isTimerRunning = false;
    private bool hasTimeLimit = false;

    // ✅ THÊM BIẾN ĐỂ KIỂM SOÁT TRẠNG THÁI LEVEL
    private bool isLevelEnded = false; // Cờ để chặn việc hiện 2 UI cùng lúc

    public override void Awake()
    {
        base.Awake();

        if (levelsConfig != null)
        {
            levelsConfig.Initialize();
        }
    }

    void Start()
    {

    }

    void Update()
    {
        UpdateTimer();
    }

    public void FadeIn(float delayTime, float fadeDuration, System.Action callback = null)
    {
        UIManager_letmath.Instance.OpenUI<UITransition>();
        UITransition trans = UIManager_letmath.Instance.GetUI<UITransition>();
        trans.SetRadius(0f); // Bắt đầu từ đen

        DOVirtual.DelayedCall(delayTime, () =>
        {
            trans.PlayRevealIn(fadeDuration, () =>
            {
                callback?.Invoke();
                UIManager_letmath.Instance.CloseUIDirectly<UITransition>();
            });
        });
    }

    // Overload: Nếu chỉ truyền 1 số thì coi như là fadeDuration (không delay)
    public void FadeIn(float fadeDuration, System.Action callback = null)
    {
        FadeIn(0f, fadeDuration, callback); // Delay = 0
    }

    // Fade Out: Từ trong sang đen (che scene hiện tại)
    public void FadeOut(float delayTime, float fadeDuration, System.Action callback = null)
    {
        UIManager_letmath.Instance.OpenUI<UITransition>();
        UITransition trans = UIManager_letmath.Instance.GetUI<UITransition>();
        trans.SetRadius(0.7f); // Bắt đầu từ hiện

        DOVirtual.DelayedCall(delayTime, () =>
        {
            trans.PlayRevealOut(fadeDuration, () =>
            {
                callback?.Invoke();
                UIManager_letmath.Instance.CloseUIDirectly<UITransition>();
            });
        });
    }

    public void FadeOut(float fadeDuration, System.Action callback = null)
    {
        FadeOut(0f, fadeDuration, callback); // Delay = 0
    }

    // ============================================
    // TIMER SYSTEM
    // ============================================

    private void UpdateTimer()
    {
        if (!isTimerRunning || !hasTimeLimit) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            OnTimeUp();
        }
    }

    private void StartTimer(float duration)
    {
        if (duration <= 0)
        {
            hasTimeLimit = false;
            isTimerRunning = false;
            return;
        }

        hasTimeLimit = true;
        timeLimit = duration;
        timeRemaining = duration;
        isTimerRunning = true;

        Debug.Log($"Timer started: {duration} seconds");
    }

    private void StopTimer()
    {
        isTimerRunning = false;
    }

    private void OnTimeUp()
    {
        isTimerRunning = false;
        Debug.Log("Time's up! Level failed.");
        OnLevelFailed();
    }

    public float GetTimeRemaining()
    {
        return timeRemaining;
    }

    public bool HasTimeLimit()
    {
        return hasTimeLimit;
    }

    public string GetFormattedTime()
    {
        if (!hasTimeLimit) return "";

        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // ============================================
    // LEVEL MANAGEMENT
    // ============================================

    public void LoadLevel(int levelNumber)
    {
        if (levelsConfig == null)
        {
            Debug.LogError("LevelsConfig is null!");
            return;
        }

        LevelInfo level = levelsConfig.GetLevel(levelNumber);

        if (level == null)
        {
            Debug.LogError($"Level {levelNumber} not found!");
            return;
        }

        if (!levelsConfig.IsLevelUnlocked(levelNumber))
        {
            Debug.LogWarning($"Level {levelNumber} is locked!");
            return;
        }

        // Xóa level cũ
        if (currentLevelInstance != null)
        {
            Destroy(currentLevelInstance);
        }

        // ✅ RESET CỜ KHI LOAD LEVEL MỚI
        isLevelEnded = false;

        // Load level mới
        currentLevelNumber = levelNumber;
        currentLevelInstance = Instantiate(level.levelPrefab);

        // Start timer
        StartTimer(level.timeLimit);

        // Hiển thị UI
        ShowGameplayUI();

        Debug.Log($"Loaded Level {levelNumber}: {level.levelName}");
    }

    public void ResetCurrentLevel()
    {
        if (currentLevelNumber >= 0)
        {
            LoadLevel(currentLevelNumber);
        }
    }

    // ✅ SỬA HÀM OnLevelCompleted
    public void OnLevelCompleted()
    {
        if (currentLevelNumber < 0) return;

        // ✅ KIỂM TRA CỜ - NẾU ĐÃ KẾT THÚC THÌ BỎ QUA
        if (isLevelEnded)
        {
            Debug.LogWarning("Level already ended! Ignoring OnLevelCompleted.");
            return;
        }

        // ✅ ĐẶT CỜ NGAY ĐẦU
        isLevelEnded = true;

        // Dừng timer
        StopTimer();

        // Đánh dấu hoàn thành
        levelsConfig.CompleteLevel(currentLevelNumber);

        // [MỚI] Spawn VFX win
        if (winVFXPrefab != null)
        {
            // Tìm vị trí player hoặc camera
            PlayerGridController player = FindObjectOfType<PlayerGridController>();
            Vector3 spawnPos = player != null ? player.transform.position : Camera.main.transform.position;
            spawnPos.y += 1f; // Nâng lên một chút

            GameObject vfx = Instantiate(winVFXPrefab, spawnPos, Quaternion.identity);
            Destroy(vfx, 3f); // Tự xóa sau 3 giây
        }

        // Hiển thị UI Win
        ShowWinUI();

        Debug.Log($"=== Level {currentLevelNumber} Completed! ===");

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(2);
        }
    }

    // ✅ SỬA HÀM OnLevelFailed
    public void OnLevelFailed()
    {
        if (currentLevelNumber < 0) return;

        // ✅ KIỂM TRA CỜ - NẾU ĐÃ KẾT THÚC THÌ BỎ QUA
        if (isLevelEnded)
        {
            Debug.LogWarning("Level already ended! Ignoring OnLevelFailed.");
            return;
        }

        // ✅ ĐẶT CỜ NGAY ĐẦU
        isLevelEnded = true;

        // Dừng timer
        StopTimer();

        // Hiển thị UI Loss
        ShowLossUI();

        Debug.Log($"=== Level {currentLevelNumber} Failed! ===");

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }
    }

    public void LoadNextLevel()
    {
        LevelInfo nextLevel = levelsConfig.GetNextLevel(currentLevelNumber);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(3);
        }

        if (nextLevel != null)
        {
            LoadLevel(nextLevel.levelNumber);
        }
        else
        {
            Debug.Log("No more levels!");
            BackToLevelSelect();
        }
    }

    public void BackToLevelSelect()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(3);
        }

        // Dừng timer
        StopTimer();

        // ✅ RESET CỜ KHI QUAY LẠI MENU
        isLevelEnded = false;

        // Xóa level hiện tại
        if (currentLevelInstance != null)
        {
            Destroy(currentLevelInstance);
            currentLevelInstance = null;
        }

        currentLevelNumber = -1;

        // Hiển thị UI Choose Level
        ShowChooseLevelUI();
    }

    // ============================================
    // UI MANAGEMENT
    // ============================================

    private void ShowChooseLevelUI()
    {
        // Refresh level buttons
        if (uiChooseLevel != null) uiChooseLevel.RefreshLevelButtons();
        UIManager_letmath.Instance.EnableLevelPanel(true);
        UIManager_letmath.Instance.EnableGameplay(false);
        UIManager_letmath.Instance.EnableWin(false);
        UIManager_letmath.Instance.EnableLoss(false);
    }

    private void ShowGameplayUI()
    {
        UIManager_letmath.Instance.EnableLevelPanel(false);
        UIManager_letmath.Instance.EnableGameplay(true);
        UIManager_letmath.Instance.EnableWin(false);
        UIManager_letmath.Instance.EnableLoss(false);

        // Force refresh level info
        if (uiGameplay != null)
        {
            uiGameplay.RefreshLevelInfo();
        }
    }

    private void ShowWinUI()
    {
        UIManager_letmath.Instance.EnableWin(true);
        UIManager_letmath.Instance.EnableGameplay(false);
        UIManager_letmath.Instance.EnableLevelPanel(false);
        UIManager_letmath.Instance.EnableLoss(false);
    }

    private void ShowLossUI()
    {
        UIManager_letmath.Instance.EnableLoss(true);
        UIManager_letmath.Instance.EnableGameplay(false);
        UIManager_letmath.Instance.EnableLevelPanel(false);
        UIManager_letmath.Instance.EnableWin(false);
    }

    public int GetCurrentLevelNumber()
    {
        return currentLevelNumber;
    }

    public LevelsConfig GetLevelsConfig()
    {
        return levelsConfig;
    }

    // ✅ THÊM HÀM PUBLIC ĐỂ CÁC CLASS KHÁC KIỂM TRA
    public bool IsLevelEnded()
    {
        return isLevelEnded;
    }
}