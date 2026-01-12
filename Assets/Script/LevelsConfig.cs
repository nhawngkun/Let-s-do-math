using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class LevelInfo
{
    public int levelNumber;
    public string levelName;
    public GameObject levelPrefab;
    
    [Header("Time Settings")]
    public float timeLimit = 60f; // Thời gian giới hạn (giây), 0 = không giới hạn
}

[CreateAssetMenu(fileName = "LevelsConfig", menuName = "Game/Levels Config")]
public class LevelsConfig : ScriptableObject
{
    [Header("All Levels - Kéo tất cả prefab vào đây")]
    public List<LevelInfo> allLevels = new List<LevelInfo>();
    
    // Lưu trạng thái level
    private Dictionary<int, bool> unlockedLevels = new Dictionary<int, bool>();
    private Dictionary<int, bool> completedLevels = new Dictionary<int, bool>();
    
    public void Initialize()
    {
        LoadProgress();
    }
    
    public LevelInfo GetLevel(int levelNumber)
    {
        return allLevels.Find(l => l.levelNumber == levelNumber);
    }
    
    public LevelInfo GetNextLevel(int currentLevelNumber)
    {
        for (int i = 0; i < allLevels.Count; i++)
        {
            if (allLevels[i].levelNumber == currentLevelNumber)
            {
                if (i + 1 < allLevels.Count)
                {
                    return allLevels[i + 1];
                }
            }
        }
        return null;
    }
    
    public bool IsLevelUnlocked(int levelNumber)
    {
        if (levelNumber == 1) return true; // Level 1 luôn mở
        return unlockedLevels.ContainsKey(levelNumber) && unlockedLevels[levelNumber];
    }
    
    public bool IsLevelCompleted(int levelNumber)
    {
        return completedLevels.ContainsKey(levelNumber) && completedLevels[levelNumber];
    }
    
    public void UnlockLevel(int levelNumber)
    {
        unlockedLevels[levelNumber] = true;
        SaveProgress();
    }
    
    public void CompleteLevel(int levelNumber)
    {
        completedLevels[levelNumber] = true;
        
        // Tự động unlock level tiếp theo
        LevelInfo nextLevel = GetNextLevel(levelNumber);
        if (nextLevel != null)
        {
            UnlockLevel(nextLevel.levelNumber);
        }
        
        SaveProgress();
    }
    
    private void SaveProgress()
    {
        foreach (var kvp in unlockedLevels)
        {
            PlayerPrefs.SetInt($"Level_{kvp.Key}_Unlocked", kvp.Value ? 1 : 0);
        }
        
        foreach (var kvp in completedLevels)
        {
            PlayerPrefs.SetInt($"Level_{kvp.Key}_Completed", kvp.Value ? 1 : 0);
        }
        
        PlayerPrefs.Save();
    }
    
    private void LoadProgress()
    {
        unlockedLevels.Clear();
        completedLevels.Clear();
        
        foreach (LevelInfo level in allLevels)
        {
            bool unlocked = PlayerPrefs.GetInt($"Level_{level.levelNumber}_Unlocked", level.levelNumber == 1 ? 1 : 0) == 1;
            bool completed = PlayerPrefs.GetInt($"Level_{level.levelNumber}_Completed", 0) == 1;
            
            unlockedLevels[level.levelNumber] = unlocked;
            completedLevels[level.levelNumber] = completed;
        }
    }
    
    public void ResetAllProgress()
    {
        unlockedLevels.Clear();
        completedLevels.Clear();
        
        // Level 1 luôn mở
        unlockedLevels[1] = true;
        
        SaveProgress();
    }
}