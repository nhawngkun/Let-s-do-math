using UnityEngine;

public class GoalPiece : GridPiece
{
    private bool isOccupied = false;
    
    // [THÊM MỚI] Để lưu màu gốc
    private Renderer objRenderer;
    private Color originalColor;

    protected override void Start()
    {
        pieceType = GridPieceType.Goal;
        base.Start();
        
        // [THÊM MỚI] Lưu lại màu gốc
        objRenderer = GetComponent<Renderer>();
        if (objRenderer != null)
        {
            originalColor = objRenderer.material.color;
        }
    }

    public override void OnPlayerEnter(PlayerGridController player)
    {
        if (isOccupied)
        {
            Debug.Log("Goal already occupied!");
            return;
        }

        isOccupied = true;
        Debug.Log("Player reached goal!");

        // Báo cho manager
        manager.ReportPlayerOnGoal();

        // Tắt player
        player.DeactivatePlayer();

        // Hiệu ứng visual
        if (objRenderer != null)
        {
            objRenderer.material.color = Color.green;
        }
    }
    
    // [THÊM MỚI] Hàm này được GridManager gọi khi Undo
    public void OnPlayerLeave()
    {
        if (!isOccupied) return;

        isOccupied = false;
        Debug.Log("Player left goal due to Undo.");
        
        // Báo cho manager (để trừ)
        manager.UnreportPlayerOnGoal();
        
        // Trả lại màu
        if (objRenderer != null)
        {
            objRenderer.material.color = originalColor;
        }
    }

    public bool IsOccupied() => isOccupied;
}