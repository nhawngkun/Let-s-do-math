using UnityEngine;
using DG.Tweening;

public class PlayerGridController : GridPiece
{
    [Header("Movement Settings")]
    public float moveDuration = 0.2f;
    public float rotateDuration = 0.15f;

    [Header("Input Keys")]
    public KeyCode upKey = KeyCode.W;
    public KeyCode downKey = KeyCode.S;
    public KeyCode leftKey = KeyCode.A;
    public KeyCode rightKey = KeyCode.D;

    private bool isMoving = false;
    private bool hasReachedGoal = false;

    protected override void Start()
    {
        pieceType = GridPieceType.Player;
        base.Start();
        Debug.Log($"Player initialized at {gridPos}");
    }

    void Update()
    {
        if (isMoving || hasReachedGoal) return;

        Vector2Int direction = Vector2Int.zero;

        if (Input.GetKeyDown(upKey) || Input.GetKeyDown(KeyCode.UpArrow))
            direction = new Vector2Int(0, 1);
        else if (Input.GetKeyDown(downKey) || Input.GetKeyDown(KeyCode.DownArrow))
            direction = new Vector2Int(0, -1);
        else if (Input.GetKeyDown(leftKey) || Input.GetKeyDown(KeyCode.LeftArrow))
            direction = new Vector2Int(-1, 0);
        else if (Input.GetKeyDown(rightKey) || Input.GetKeyDown(KeyCode.RightArrow))
            direction = new Vector2Int(1, 0);

        if (direction != Vector2Int.zero)
        {
            TryMove(direction);
        }
    }
    
    // [MỚI] Hàm để nhận input từ mobile UI
    public void OnMobileInput(Vector2Int direction)
    {
        if (isMoving || hasReachedGoal) return;
        
        if (direction != Vector2Int.zero)
        {
            TryMove(direction);
        }
    }

    private void TryMove(Vector2Int direction)
    {
        if (isMoving) return;
        isMoving = true; 
        
        manager.BeginNewUndoStep();
        manager.AddMoveToCurrentStep(this, gridPos);

        Vector2Int targetPos = gridPos + direction;

        if (!manager.IsWalkable(targetPos))
        {
            manager.DiscardUndoStep();
            isMoving = false;
            return;
        }

        GridPiece pieceAtTarget = manager.GetMovingPieceAt(targetPos);

        if (pieceAtTarget != null)
        {
            bool canPush = pieceAtTarget.CanBePushed(direction);
            if (canPush)
            {
                MoveTo(targetPos, direction, (pieceAtTarget as PushableBox));
            }
            else
            {
                manager.DiscardUndoStep();
                isMoving = false;
            }
        }
        else
        {
            MoveTo(targetPos, direction, null);
        }
    }

    private void MoveTo(Vector2Int newPos, Vector2Int direction, PushableBox pushedBox)
    {
        manager.MovePiece(this, newPos);
        Vector3 targetWorld = manager.GridToWorld(newPos, transform.position.y);
        
        // [MỚI] Phát âm thanh di chuyển
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(0);
        }
        
        float targetAngleY = GetRotationAngle(direction);
        Sequence moveSequence = DOTween.Sequence();
        
        if (Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.y, targetAngleY)) > 0.1f)
        {
            moveSequence.Append(
                transform.DORotate(new Vector3(0, targetAngleY, 0), rotateDuration)
                    .SetEase(Ease.OutQuad)
            );
        }
        
        moveSequence.Append(
            transform.DOMove(targetWorld, moveDuration)
                .SetEase(Ease.OutQuad)
        );
        
        moveSequence.OnComplete(() =>
        {
            isMoving = false;
            CheckGroundInteraction();
            manager.CheckForEquations();
            manager.CommitUndoStep();
        });
    }

    private float GetRotationAngle(Vector2Int direction)
    {
        if (direction == Vector2Int.up) return 0f;
        else if (direction == Vector2Int.right) return 90f;
        else if (direction == Vector2Int.down) return 180f;
        else if (direction == Vector2Int.left) return 270f;
        return transform.eulerAngles.y;
    }

    private void CheckGroundInteraction()
    {
        GridPiece ground = manager.GetGroundPieceAt(gridPos);
        if (ground != null)
        {
            ground.OnPlayerEnter(this);
        }
    }

    public void DeactivatePlayer()
    {
        hasReachedGoal = true;
    }
    
    public void ReactivatePlayer()
    {
        hasReachedGoal = false;
    }

    public override Tween GetUndoAnimation(Vector2Int fromPos, Vector2Int toPos, float duration)
    {
        Vector3 targetWorld = manager.GridToWorld(toPos, transform.position.y);
        
        // [MỚI] Phát âm thanh undo
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(0);
        }
        
        Vector2Int direction = toPos - fromPos; 
        float targetAngleY = GetRotationAngle(direction);

        Sequence undoSeq = DOTween.Sequence();
        
        if (Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.y, targetAngleY)) > 0.1f)
        {
            undoSeq.Append(
                transform.DORotate(new Vector3(0, targetAngleY, 0), rotateDuration)
                    .SetEase(Ease.OutQuad)
            );
        }
        
        undoSeq.Append(
            transform.DOMove(targetWorld, duration)
                .SetEase(Ease.OutQuad)
        );
        
        return undoSeq;
    }
}