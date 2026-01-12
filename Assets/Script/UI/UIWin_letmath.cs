using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class UIWin_letmath : UICanvas
{
    [Header("Buttons")]
    public Button nextLevelButton;
    public Button backToMenuButton;

    [Header("Win Panel")]
    public GameObject winPanel;


    [Header("Animations")]
    public float fadeInDuration = 0.5f;
    public float scaleUpDuration = 0.3f;



    void Start()
    {
        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.AddListener(OnNextLevelButtonClicked);
        }

        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.AddListener(OnBackToMenuButtonClicked);
        }
    }

    void OnEnable()
    {
        UpdateUI();
        PlayWinAnimation();
    }

    private void UpdateUI()
    {
        if (GameManager.Instance == null) return;

        int currentLevel = GameManager.Instance.GetCurrentLevelNumber();
        if (currentLevel < 0) return;

        LevelInfo levelInfo = GameManager.Instance.GetLevelsConfig().GetLevel(currentLevel);


        // Kiểm tra có level tiếp theo không
        LevelInfo nextLevel = GameManager.Instance.GetLevelsConfig().GetNextLevel(currentLevel);
        if (nextLevelButton != null)
        {
            nextLevelButton.gameObject.SetActive(nextLevel != null);
        }
    }

    private void PlayWinAnimation()
    {
        if (winPanel == null) return;

        winPanel.transform.localScale = Vector3.zero;


        winPanel.transform.DOScale(Vector3.one, scaleUpDuration).SetEase(Ease.OutBack);
    }

    private void OnNextLevelButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadNextLevel();
        }
    }

    private void OnBackToMenuButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.BackToLevelSelect();
        }
    }
}