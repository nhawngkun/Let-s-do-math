using UnityEngine;
using UnityEngine.UI;

public class UISetting_letmath : UICanvas
{
    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Fill Images")]
    [SerializeField] private Image musicFillImage;
    [SerializeField] private Image sfxFillImage;

    private void Start()
    {
        InitializeVolume();
        SetupSliders();
    }

    private void InitializeVolume()
    {
        
        float musicVol = SoundManager.Instance.GetMusicVolume();
        float sfxVol = SoundManager.Instance.GetSFXVolume();

        if (musicSlider != null)
            musicSlider.value = musicVol;

        if (sfxSlider != null)
            sfxSlider.value = sfxVol;

        if (musicFillImage != null)
            musicFillImage.fillAmount = musicVol;

        if (sfxFillImage != null)
            sfxFillImage.fillAmount = sfxVol;
    }

    private void SetupSliders()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(OnSFXSliderChanged);
    }

    public void OnMusicSliderChanged(float value)
    {
        SoundManager.Instance.SetMusicVolume(value);

        if (musicFillImage != null)
            musicFillImage.fillAmount = value;
    }

    public void OnSFXSliderChanged(float value)
    {
        SoundManager.Instance.SetSFXVolume(value);

        if (sfxFillImage != null)
            sfxFillImage.fillAmount = value;
    }

    public void Back()
    {
        UIManager_letmath.Instance.CloseUI<UISetting_letmath>(0.3f);
        
        SoundManager.Instance.PlayVFXSound(0);
        
    }
}
