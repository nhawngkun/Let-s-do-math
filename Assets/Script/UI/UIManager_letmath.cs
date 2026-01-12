using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using DG.Tweening;

public class UIManager_letmath : Singleton<UIManager_letmath>
{
    [SerializeField] private List<UICanvas> uiCanvases;
    [SerializeField] private CanvasGroup gameOverPopUp_letmath, howToPlay_letmath, home_letmath, winPopUp_letmath, settingPanel_letmath, goButton, Loss_letmath, gamplayPanel_letmath, levelPanel_letmath, shopPanel;
    private float time = 0.5f;

    public Transform _effects;
    private bool isPaused = false;

    public override void Awake()
    {
        base.Awake();
        InitializeUICanvases();
    }
    void Start()
    {
        UIManager_letmath.Instance.OpenUI<UIhome_letmath>();
    }
    public void EnableGameOverPopUp(bool enable)
    {
        if (enable) gameOverPopUp_letmath.DOFade(1f, time).Play();
        else gameOverPopUp_letmath.DOFade(0f, time).Play();
        gameOverPopUp_letmath.blocksRaycasts = enable;
    }
    public void EnableLoss(bool enable)
    {
        if (enable) Loss_letmath.DOFade(1f, time).Play();
        else Loss_letmath.DOFade(0f, time).Play();
        Loss_letmath.blocksRaycasts = enable;
        Loss_letmath.interactable = enable;

    }
    public void EnableHowToPlay(bool enable)
    {
        if (enable) howToPlay_letmath.DOFade(1f, time).Play();
        else howToPlay_letmath.DOFade(0f, time).Play();
        howToPlay_letmath.blocksRaycasts = enable;
        howToPlay_letmath.interactable = enable;
    }
    public void EnableHome(bool enable)
    {
        if (enable) home_letmath.DOFade(1f, time).Play();
        else home_letmath.DOFade(0f, time).Play();
        home_letmath.blocksRaycasts = enable;
        home_letmath.interactable = enable;
    }

    public void EnableWin(bool enable)
    {
        if (enable) winPopUp_letmath.DOFade(1f, time).Play();
        else winPopUp_letmath.DOFade(0f, time).Play();
        winPopUp_letmath.blocksRaycasts = enable;
        winPopUp_letmath.interactable = enable;
    }

    public void EnableSettingPanel(bool enable)
    {
        if (enable) settingPanel_letmath.DOFade(1f, time).Play();
        else settingPanel_letmath.DOFade(0f, time).Play();
        settingPanel_letmath.blocksRaycasts = enable;
        settingPanel_letmath.interactable = enable;
    }

    public void EnableGo(bool enable)
    {
        if (enable) goButton.DOFade(1f, time).Play();
        else goButton.DOFade(0f, time).Play();
        goButton.blocksRaycasts = enable;
    }

    public void EnableGameplay(bool enable)
    {
        if (enable) gamplayPanel_letmath.DOFade(1f, time).Play();
        else gamplayPanel_letmath.DOFade(0f, time).Play();
        gamplayPanel_letmath.blocksRaycasts = enable;
        gamplayPanel_letmath.interactable = enable;
    }

    public void EnableLevelPanel(bool enable)
    {
        if (enable) levelPanel_letmath.DOFade(1f, time).Play();
        else levelPanel_letmath.DOFade(0f, time).Play();
        levelPanel_letmath.blocksRaycasts = enable;
        levelPanel_letmath.interactable = enable;
    }


    private void InitializeUICanvases()
    {
        foreach (var canvas in uiCanvases)
        {

            CanvasGroup canvasGroup = canvas.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = canvas.gameObject.AddComponent<CanvasGroup>();
            }


            canvas.gameObject.SetActive(true);
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public T OpenUI<T>() where T : UICanvas
    {
        T canvas = GetUI<T>();
        if (canvas != null)
        {
            canvas.Setup();
            canvas.Open();
        }
        return canvas;
    }

    public void CloseUI<T>(float time) where T : UICanvas
    {
        T canvas = GetUI<T>();
        if (canvas != null)
        {
            canvas.Close(time);
        }
    }

    public void CloseUIDirectly<T>() where T : UICanvas
    {
        T canvas = GetUI<T>();
        if (canvas != null)
        {
            canvas.CloseDirectly();
        }
    }

    public bool IsUIOpened<T>() where T : UICanvas
    {
        T canvas = GetUI<T>();
        if (canvas == null) return false;

        CanvasGroup canvasGroup = canvas.GetComponent<CanvasGroup>();
        return canvasGroup != null && canvasGroup.alpha > 0f;
    }

    public T GetUI<T>() where T : UICanvas
    {
        return uiCanvases.Find(c => c is T) as T;
    }





    public void CloseAll()
    {
        foreach (var canvas in uiCanvases)
        {
            CanvasGroup canvasGroup = canvas.GetComponent<CanvasGroup>();
            if (canvasGroup != null && canvasGroup.alpha > 0f)
            {
                canvas.Close(0);
            }
        }
    }
    public void EnableShop(bool enable)
    {
        if (enable) shopPanel.DOFade(1f, time).Play();
        else shopPanel.DOFade(0f, time).Play();
        shopPanel.blocksRaycasts = enable;
        shopPanel.interactable = enable;
    }

    public void PauseGame()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0 : 1;
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}