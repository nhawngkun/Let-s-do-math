using UnityEngine;
using DG.Tweening; // Phải có

public enum GridPieceType
{
    Wall,
    Box,
    Player,
    Goal,
    Result
}

public class GridPiece : MonoBehaviour
{
    [Tooltip("Loại của piece này")]
    public GridPieceType pieceType;

    [HideInInspector]
    public Vector2Int gridPos;

    protected GridManager manager;

    protected virtual void Start()
    {
        manager = GridManager.Instance;
        if (manager == null)
        {
            Debug.LogError("Không tìm thấy GridManager!");
            return;
        }

        Vector2Int calculatedPos = manager.WorldToGrid(transform.position);
        float originalY = transform.position.y;
        transform.position = manager.GridToWorld(calculatedPos, originalY);

        this.gridPos = calculatedPos;
        manager.RegisterPiece(this);
    }

    public virtual void OnPlayerEnter(PlayerGridController player)
    {
        // Base không làm gì
    }

    public virtual bool CanBePushed(Vector2Int direction)
    {
        return false;
    }

    // [SỬA LỖI] Cập nhật hàm này để nhận 2 vị trí (from/to)
    // Giúp Player tính toán hướng quay mặt
    public virtual Tween GetUndoAnimation(Vector2Int fromPos, Vector2Int toPos, float duration)
    {
        // Animation cơ bản là di chuyển
        Vector3 targetWorld = manager.GridToWorld(toPos, transform.position.y);
        return transform.DOMove(targetWorld, duration)
            .SetEase(Ease.OutQuad);
    }
}