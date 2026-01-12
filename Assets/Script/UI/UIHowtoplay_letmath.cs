using UnityEngine;

public class UIHowtoplay_letmath : UICanvas
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void back()
    {
        UIManager_letmath.Instance.CloseUIDirectly<UIHowtoplay_letmath>();
        SoundManager.Instance.PlayVFXSound(3);
    }
}
