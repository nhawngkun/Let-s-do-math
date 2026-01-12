using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UILoss_letmath : UICanvas
{
    [Header("Buttons")]
    public Button retryButton;
    public Button backToMenuButton;

    [Header("Text")]
    public TextMeshProUGUI lossMessageText;

    void Start()
    {
        if (retryButton != null)
        {
            retryButton.onClick.AddListener(OnRetryButtonClicked);
        }

        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.AddListener(OnBackToMenuClicked);
        }
    }

    void OnEnable()
    {
        if (lossMessageText != null)
        {
            lossMessageText.text = "Time's Up!";
        }
    }

    private void OnRetryButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetCurrentLevel();
        }
    }

    private void OnBackToMenuClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.BackToLevelSelect();
            
        }
    }
}