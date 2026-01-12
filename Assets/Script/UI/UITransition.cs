using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UITransition : UICanvas
{
    [SerializeField] private Image targetImage;
    private Material _mat;

    protected override void Awake()
    {
        base.Awake();
        
        _mat = Instantiate(targetImage.material);
        targetImage.material = _mat;

        var r = targetImage.rectTransform.rect;
        float aspect = r.width / r.height;
        _mat.SetVector("_Aspect", new Vector4(aspect, 1, 0, 0));
    }

    // ✅ THÊM THAM SỐ duration VÀO HÀM!
    public void PlayRevealIn(float duration, System.Action callback = null)
    {
        DOTween.To(() => _mat.GetFloat("_Radius"),
                   x => _mat.SetFloat("_Radius", x),
                   0.7f, duration) // ← DÙNG duration THAY VÌ 2f HARDCODE!
            .SetEase(Ease.Linear)
            .OnComplete(() => callback?.Invoke());
    }

    public void SetRadius(float x)
    {
        _mat.SetFloat("_Radius", x);
    }

    // ✅ THÊM THAM SỐ duration VÀO HÀM!
    public void PlayRevealOut(float duration, System.Action callback = null)
    {
        DOTween.To(() => _mat.GetFloat("_Radius"),
                   x => _mat.SetFloat("_Radius", x),
                   0f, duration) // ← DÙNG duration THAY VÌ 2f HARDCODE!
            .SetEase(Ease.Linear)
            .OnComplete(() => callback?.Invoke());
    }
}