using UnityEngine;

public class UIhome_letmath : UICanvas
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void PlayGame()
    {
        UIManager_letmath.Instance.EnableShop(false);
       
        UIManager_letmath.Instance.EnableLevelPanel(true);
       
           
            //UIManager.Instance.OpenUI<UIChooseLevel>();
            SoundManager.Instance.PlayVFXSound(3);
       

    }
    public void HowToPlay()
    {
        UIManager_letmath.Instance.OpenUI<UIHowtoplay_letmath>();
        SoundManager.Instance.PlayVFXSound(3);
    }
    public void setting()
    {
        UIManager_letmath.Instance.OpenUI<UISetting_letmath>();
        SoundManager.Instance.PlayVFXSound(3);
    }
}
