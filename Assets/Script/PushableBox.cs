using UnityEngine;
using DG.Tweening;

public enum BoxType
{
    Number,
    Add,
    Subtract,
    Multiply,
    Divide
}

public class PushableBox : GridPiece
{
    [Header("Box Settings")]
    public float moveDuration = 0.2f;
    public float jumpHeight = 0.3f;

    [Header("Math Logic")]
    [Tooltip("Loại của box này (Số, Cộng, Trừ...)")]
    public BoxType boxType = BoxType.Number;

    [Tooltip("Giá trị của box nếu là 'Number' (0-9)")]
    public int numberValue = 0;
    
    [HideInInspector]
    public bool isChecked = false;

    protected override void Start()
    {
        pieceType = GridPieceType.Box;
        base.Start();
    }
    
    public override bool CanBePushed(Vector2Int direction)
    {
        Vector2Int targetPos = gridPos + direction;

        if (!manager.IsWalkable(targetPos))
        {
            Debug.Log($"Box at {gridPos} CANNOT push - target {targetPos} is Wall or OOB!");
            return false;
        }

        GridPiece pieceAtTarget = manager.GetMovingPieceAt(targetPos);

        if (pieceAtTarget != null)
        {
            Debug.Log($"Box at {gridPos} trying to push next piece at {targetPos}");
            bool canPushNext = pieceAtTarget.CanBePushed(direction);

            if (!canPushNext)
            {
                Debug.Log($"Box at {gridPos} CANNOT push - target piece at {targetPos} is blocked!");
                return false;
            }
        }
        
        // Báo cho manager biết vị trí CŨ trước khi đẩy
        manager.AddMoveToCurrentStep(this, gridPos);

        Debug.Log($"Box at {gridPos} pushing to {targetPos}");
        PushTo(targetPos);
        return true;
    }

    private void PushTo(Vector2Int newPos)
    {
        Debug.Log($"Box pushed from {gridPos} to {newPos}");
        
        manager.MovePiece(this, newPos);

        Vector3 targetWorld = manager.GridToWorld(newPos, transform.position.y);
        Sequence jumpSeq = DOTween.Sequence();
        jumpSeq.Append(transform.DOMoveY(transform.position.y + jumpHeight, moveDuration * 0.5f));
        jumpSeq.Join(transform.DOMove(
            new Vector3(targetWorld.x, transform.position.y + jumpHeight, targetWorld.z),
            moveDuration
        ).SetEase(Ease.Linear));
        jumpSeq.Append(transform.DOMoveY(targetWorld.y, moveDuration * 0.5f));
    }
    
    // THÊM HÀM NÀY để xử lý animation undo
    public override Tween GetUndoAnimation(Vector2Int fromPos, Vector2Int toPos, float duration)
    {
        Vector3 targetWorld = manager.GridToWorld(toPos, transform.position.y);
        
        // Animation nhảy ngược lại như khi push
        Sequence jumpSeq = DOTween.Sequence();
        jumpSeq.Append(transform.DOMoveY(transform.position.y + jumpHeight, duration * 0.5f));
        jumpSeq.Join(transform.DOMove(
            new Vector3(targetWorld.x, transform.position.y + jumpHeight, targetWorld.z),
            duration
        ).SetEase(Ease.Linear));
        jumpSeq.Append(transform.DOMoveY(targetWorld.y, duration * 0.5f));
        
        return jumpSeq;
    }
}