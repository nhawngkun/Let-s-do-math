using UnityEngine;
using DG.Tweening;

public class ResultPiece : GridPiece
{
    [Header("Result Settings")]
    [Tooltip("Giá trị kết quả mà ô này đại diện (ví dụ: 6)")]
    public int resultValue = 0;
    
    [Tooltip("Prefab hiệu ứng biến mất (optional)")]
    public GameObject disappearEffect;
    
    [Tooltip("Thời gian delay trước khi xóa (để đợi box animation hoàn thành)")]
    public float removeDelay = 0.5f;

    protected override void Start()
    {
        pieceType = GridPieceType.Result;
        base.Start();
        disappearEffect?.SetActive(false);
        // Bạn có thể thêm code để hiển thị resultValue ở đây (ví dụ: dùng TextMeshPro)
    }

    // Hàm này được GridManager gọi khi có kết quả đúng
    public void OnResultMatch()
    {
        Debug.Log($"Result piece at {gridPos} with value {resultValue} matched!");
        
        // Delay để đợi box animation hoàn thành trước khi xóa
        Invoke("RemoveResult", removeDelay);
    }
    
    private void RemoveResult()
    {
        // Báo cho manager để xóa khỏi logic
        manager.UnregisterResultPiece(this);

        // Hiệu ứng
        disappearEffect?.SetActive(true);

        // Biến mất
        transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack).OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }
}