using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButton : MonoBehaviour
{
    [Header("References")]
    public Image buttonImage;
    public TextMeshProUGUI levelNumberText;
    public Button button;
    public GameObject lockIcon;
    
    [Header("UI Images - Kéo ảnh vào đây")]
    public Image unlockedImage;      // Ảnh level đã mở nhưng chưa qua
    public Image lockedImage;        // Ảnh level chưa mở
    public Image completedImage;     // Ảnh level đã hoàn thành
    
    private LevelInfo levelInfo;
    private LevelsConfig levelsConfig;
    
    public void Setup(LevelInfo info, LevelsConfig config)
    {
        levelInfo = info;
        levelsConfig = config;
        
        UpdateVisuals();
        
        // Setup button click
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnButtonClicked);
    }
    
    public void UpdateVisuals()
    {
        if (levelInfo == null || levelsConfig == null) return;
        
        // Update level number
        if (levelNumberText != null)
        {
            levelNumberText.text = levelInfo.levelNumber.ToString();
        }
        
        bool isUnlocked = levelsConfig.IsLevelUnlocked(levelInfo.levelNumber);
        bool isCompleted = levelsConfig.IsLevelCompleted(levelInfo.levelNumber);
        
        // Ẩn tất cả ảnh trước
        if (unlockedImage != null) unlockedImage.gameObject.SetActive(false);
        if (lockedImage != null) lockedImage.gameObject.SetActive(false);
        if (completedImage != null) completedImage.gameObject.SetActive(false);
        
        // Hiển thị ảnh phù hợp
        if (isCompleted)
        {
            if (completedImage != null) completedImage.gameObject.SetActive(true);
        }
        else if (isUnlocked)
        {
            if (unlockedImage != null) unlockedImage.gameObject.SetActive(true);
        }
        else
        {
            if (lockedImage != null) lockedImage.gameObject.SetActive(true);
        }
        
        // Lock icon (optional - có thể bỏ nếu dùng lockedImage)
        if (lockIcon != null)
        {
            lockIcon.SetActive(!isUnlocked);
        }
        
        // Button interactable
        if (button != null)
        {
            button.interactable = isUnlocked;
        }
    }
    
    private void OnButtonClicked()
    {
        if (levelInfo != null && GameManager.Instance != null)
        {
            GameManager.Instance.LoadLevel(levelInfo.levelNumber);
            SoundManager.Instance.PlayVFXSound(3);
            
        }
    }
}
