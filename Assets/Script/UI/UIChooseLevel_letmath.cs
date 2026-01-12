using UnityEngine;
using System.Collections.Generic;

public class UIChooseLevel_letmath : UICanvas
{
    [Header("References")]
    public GameObject levelButtonPrefab;
    public Transform levelButtonsContainer; // Content của ScrollView
    
    private List<LevelButton> levelButtons = new List<LevelButton>();

    void OnEnable()
    {
        if (levelButtons.Count == 0)
        {
            GenerateLevelButtons();
        }
        else
        {
            RefreshLevelButtons();
        }
    }
    public void backToMenu()
    {
        UIManager_letmath.Instance.CloseUI<UIChooseLevel_letmath>(0.2f);
        UIManager_letmath.Instance.OpenUI<UIhome_letmath>();
        SoundManager.Instance.PlayVFXSound(3);
    }
    
    private void GenerateLevelButtons()
    {
        if (GameManager.Instance == null || GameManager.Instance.GetLevelsConfig() == null)
        {
            Debug.LogError("GameManager or LevelsConfig is null!");
            return;
        }
        
        if (levelButtonPrefab == null || levelButtonsContainer == null)
        {
            Debug.LogError("Missing references in UIChooseLevel!");
            return;
        }
        
        // Xóa button cũ
        ClearLevelButtons();
        
        LevelsConfig config = GameManager.Instance.GetLevelsConfig();
        
        // Tạo button cho mỗi level
        foreach (LevelInfo levelInfo in config.allLevels)
        {
            GameObject buttonObj = Instantiate(levelButtonPrefab, levelButtonsContainer);
            LevelButton levelButton = buttonObj.GetComponent<LevelButton>();
            
            if (levelButton != null)
            {
                levelButton.Setup(levelInfo, config);
                levelButtons.Add(levelButton);
            }
        }
        
        Debug.Log($"Generated {levelButtons.Count} level buttons");
    }
    
    private void ClearLevelButtons()
    {
        foreach (LevelButton button in levelButtons)
        {
            if (button != null)
            {
                Destroy(button.gameObject);
            }
        }
        levelButtons.Clear();
    }
    
    public void RefreshLevelButtons()
    {
        foreach (LevelButton button in levelButtons)
        {
            if (button != null)
            {
                button.UpdateVisuals();
            }
        }
    }
    
    // Button để reset (for testing)
    public void OnResetProgressButtonClicked()
    {
        if (GameManager.Instance != null && GameManager.Instance.GetLevelsConfig() != null)
        {
            GameManager.Instance.GetLevelsConfig().ResetAllProgress();
            RefreshLevelButtons();
        }
    }
}