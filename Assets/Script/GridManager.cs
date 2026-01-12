using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

// Lớp định nghĩa một bước đi
public class UndoStep
{
    public List<PieceMove> movesInThisTurn = new List<PieceMove>();
    public void AddMove(GridPiece piece, Vector2Int from)
    {
        if (movesInThisTurn.FindIndex(m => m.piece == piece) == -1)
        {
            movesInThisTurn.Add(new PieceMove(piece, from));
        }
    }
}

// Struct định nghĩa 1 di chuyển
public struct PieceMove
{
    public GridPiece piece;
    public Vector2Int fromPos;
    public PieceMove(GridPiece p, Vector2Int from)
    {
        piece = p;
        fromPos = from;
    }
}


public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid Settings")]
    public float cellSize = 1f;
    public Vector3 gridOrigin = Vector3.zero;
    public GameObject floorTilePrefab;

    [Header("Controls")]
    public KeyCode undoKey = KeyCode.B;
    public float undoMoveDuration = 0.2f;

    [Header("Grid Bounds")]
    public int gridMinX = -5;
    public int gridMaxX = 5;
    public int gridMinZ = -5;
    public int gridMaxZ = 5;

    [Header("Visual Settings (Editor)")]
    public int gridWidth = 10;
    public int gridHeight = 10;
    public Color gridColor = new Color(1, 1, 1, 0.2f);
    public bool showGrid = true;

    private Dictionary<Vector2Int, GridPiece> movingPieces = new Dictionary<Vector2Int, GridPiece>();
    private Dictionary<Vector2Int, GridPiece> groundLayer = new Dictionary<Vector2Int, GridPiece>();
    private List<ResultPiece> activeResultPieces = new List<ResultPiece>();
    private List<PushableBox> allBoxes = new List<PushableBox>();

    private int totalPlayers = 0;
    private int totalGoals = 0;
    private int playersOnGoal = 0;

    // --- HỆ THỐNG UNDO ---
    private Stack<UndoStep> undoHistory = new Stack<UndoStep>();
    private UndoStep currentUndoStep;
    private bool isUndoing = false;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(Instance.gameObject);
        Instance = this;
        this.enabled = true;
        ResetCounters();
    }

    void Start()
    {
        CreateFloorTiles();
    }

    void Update()
    {
        if (Input.GetKeyDown(undoKey) && !isUndoing)
        {
            PerformUndo();
        }
    }

    private void CreateFloorTiles()
    {
        if (floorTilePrefab == null) return;
        Transform floorParent = new GameObject("[FloorTiles]").transform;
        floorParent.SetParent(this.transform);
        floorParent.position = gridOrigin;
        for (int x = gridMinX; x <= gridMaxX; x++)
        {
            for (int z = gridMinZ; z <= gridMaxZ; z++)
            {
                Vector2Int gridPos = new Vector2Int(x, z);
                Vector3 worldPos = GridToWorld(gridPos, -0.7f);
                Instantiate(floorTilePrefab, worldPos, Quaternion.identity, floorParent);
            }
        }
    }

    private void ResetCounters()
    {
        totalPlayers = 0;
        totalGoals = 0;
        playersOnGoal = 0;
        movingPieces.Clear();
        groundLayer.Clear();
        activeResultPieces.Clear();
        allBoxes.Clear();
        undoHistory.Clear();
        currentUndoStep = null;
    }

    // --- Quản lý Piece ---

    public void RegisterPiece(GridPiece piece)
    {
        Vector2Int gridPos = piece.gridPos;
        switch (piece.pieceType)
        {
            case GridPieceType.Player:
                movingPieces[gridPos] = piece;
                totalPlayers++;
                break;
            case GridPieceType.Box:
                movingPieces[gridPos] = piece;
                allBoxes.Add(piece as PushableBox);
                break;
            case GridPieceType.Wall:
                groundLayer[gridPos] = piece;
                break;
            case GridPieceType.Goal:
                groundLayer[gridPos] = piece;
                totalGoals++;
                break;
            case GridPieceType.Result:
                groundLayer[gridPos] = piece;
                activeResultPieces.Add(piece as ResultPiece);
                break;
        }
    }

    public void UnregisterResultPiece(ResultPiece piece)
    {
        if (activeResultPieces.Contains(piece)) activeResultPieces.Remove(piece);
        if (groundLayer.ContainsKey(piece.gridPos)) groundLayer.Remove(piece.gridPos);
    }

    public void MovePiece(GridPiece piece, Vector2Int newPos)
    {
        if (movingPieces.ContainsKey(piece.gridPos)) movingPieces.Remove(piece.gridPos);
        movingPieces[newPos] = piece;
        piece.gridPos = newPos;
    }

    public void RemoveMovingPiece(Vector2Int pos)
    {
        if (movingPieces.ContainsKey(pos))
        {
            if (movingPieces[pos].pieceType == GridPieceType.Box)
            {
                allBoxes.Remove(movingPieces[pos] as PushableBox);
            }
            movingPieces.Remove(pos);
        }
    }

    public GridPiece GetMovingPieceAt(Vector2Int pos)
    {
        GridPiece piece;
        movingPieces.TryGetValue(pos, out piece);
        return piece;
    }

    public GridPiece GetGroundPieceAt(Vector2Int pos)
    {
        GridPiece piece;
        groundLayer.TryGetValue(pos, out piece);
        return piece;
    }

    // --- Logic Di chuyển / Va chạm ---

    public bool IsInBounds(Vector2Int pos)
    {
        return pos.x >= gridMinX && pos.x <= gridMaxX &&
               pos.y >= gridMinZ && pos.y <= gridMaxZ;
    }

    public bool IsWalkable(Vector2Int pos)
    {
        if (!IsInBounds(pos)) return false;
        if (groundLayer.ContainsKey(pos))
        {
            GridPiece ground = groundLayer[pos];
            if (ground.pieceType == GridPieceType.Wall || ground.pieceType == GridPieceType.Result)
            {
                return false;
            }
        }
        return true;
    }

    public bool CanMoveTo(Vector2Int pos)
    {
        if (!IsWalkable(pos)) return false;
        if (movingPieces.ContainsKey(pos)) return false;
        return true;
    }

    // --- Logic Phương trình ---

    public void CheckForEquations()
    {
        Debug.Log("--- Checking for equations ---");
        foreach (PushableBox box in allBoxes) { box.isChecked = false; }
        Vector2Int[] directions = { Vector2Int.right, Vector2Int.down };
        foreach (PushableBox startBox in allBoxes)
        {
            if (startBox.boxType == BoxType.Number && !startBox.isChecked)
            {
                foreach (Vector2Int dir in directions)
                {
                    ScanChain(startBox, dir);
                }
            }
        }
    }
    
    private void ScanChain(PushableBox startBox, Vector2Int direction)
    {
        List<PushableBox> rawChain = new List<PushableBox>();
        rawChain.Add(startBox);
        startBox.isChecked = true;
        PushableBox currentBox = startBox;
        while (true)
        {
            Vector2Int nextPos = currentBox.gridPos + direction;
            GridPiece nextPiece = GetMovingPieceAt(nextPos);
            if (nextPiece == null || !(nextPiece is PushableBox)) break;
            PushableBox nextBox = nextPiece as PushableBox;
            rawChain.Add(nextBox);
            nextBox.isChecked = true;
            currentBox = nextBox;
        }
        List<Token> tokens = ParseTokens(rawChain);
        if (IsValidEquation(tokens))
        {
            EvaluateAndTrigger(tokens);
        }
    }
    
    private class Token
    {
        public bool isNumber; public int numberValue; public BoxType operatorType;
        public Token(int value) { isNumber = true; numberValue = value; }
        public Token(BoxType op) { isNumber = false; operatorType = op; }
    }
    
    private List<Token> ParseTokens(List<PushableBox> boxes)
    {
        List<Token> tokens = new List<Token>();
        int currentNumber = 0; bool buildingNumber = false;
        foreach (PushableBox box in boxes)
        {
            if (box.boxType == BoxType.Number)
            {
                currentNumber = currentNumber * 10 + box.numberValue;
                buildingNumber = true;
            }
            else
            {
                if (buildingNumber)
                {
                    tokens.Add(new Token(currentNumber));
                    currentNumber = 0;
                    buildingNumber = false;
                }
                tokens.Add(new Token(box.boxType));
            }
        }
        if (buildingNumber) { tokens.Add(new Token(currentNumber)); }
        return tokens;
    }
    
    private bool IsValidEquation(List<Token> tokens)
    {
        if (tokens.Count < 3) return false;
        if (tokens.Count % 2 == 0) return false;
        for (int i = 0; i < tokens.Count; i++)
        {
            if (i % 2 == 0) { if (!tokens[i].isNumber) return false; }
            else { if (tokens[i].isNumber) return false; }
        }
        return true;
    }
    
    private void EvaluateAndTrigger(List<Token> tokens)
    {
        string debugChain = tokens[0].numberValue.ToString();
        for (int i = 1; i < tokens.Count; i += 2) { debugChain += $" {tokens[i].operatorType} {tokens[i + 1].numberValue}"; }

        List<Token> mdPassTokens = new List<Token>();
        int k = 0;
        while (k < tokens.Count)
        {
            Token currentToken = tokens[k];
            if (currentToken.isNumber)
            {
                mdPassTokens.Add(currentToken);
                k++;
            }
            else
            {
                if (currentToken.operatorType == BoxType.Add || currentToken.operatorType == BoxType.Subtract)
                {
                    mdPassTokens.Add(currentToken);
                    k++;
                }
                else if (currentToken.operatorType == BoxType.Multiply || currentToken.operatorType == BoxType.Divide)
                {
                    Token leftNumToken = mdPassTokens[mdPassTokens.Count - 1];
                    Token opToken = currentToken;
                    Token rightNumToken = tokens[k + 1];
                    int leftVal = leftNumToken.numberValue;
                    int rightVal = rightNumToken.numberValue;
                    int result = 0;
                    if (opToken.operatorType == BoxType.Multiply) { result = leftVal * rightVal; }
                    else { result = (rightVal != 0) ? leftVal / rightVal : 0; }
                    Token resultToken = new Token(result);
                    mdPassTokens[mdPassTokens.Count - 1] = resultToken;
                    k += 2;
                }
            }
        }

        int currentValue = mdPassTokens[0].numberValue;
        for (int j = 1; j < mdPassTokens.Count; j += 2)
        {
            Token opToken = mdPassTokens[j];
            Token numToken = mdPassTokens[j + 1];
            int nextValue = numToken.numberValue;
            if (opToken.operatorType == BoxType.Add) { currentValue += nextValue; }
            else { currentValue -= nextValue; }
        }

        Debug.Log($"Equation found: {debugChain} = {currentValue}");
        TriggerResults(currentValue);
    }
    
    private void TriggerResults(int resultValue)
    {
        List<ResultPiece> matchedPieces = new List<ResultPiece>();
        foreach (ResultPiece piece in activeResultPieces)
        {
            if (piece.resultValue == resultValue) { matchedPieces.Add(piece); }
        }
        if (matchedPieces.Count > 0)
        {
            Debug.Log($"!!! Found {matchedPieces.Count} matches for result {resultValue} !!!");
            foreach (ResultPiece match in matchedPieces) { match.OnResultMatch(); }
        }
    }

    // --- Logic Win Condition ---

    public void ReportPlayerOnGoal()
    {
        playersOnGoal++;
        CheckWinCondition();
    }

    public void UnreportPlayerOnGoal()
    {
        playersOnGoal--;
    }

    private void CheckWinCondition()
    {
        if (playersOnGoal > 0 &&
            playersOnGoal == totalPlayers &&
            totalPlayers == totalGoals)
        {
            Debug.Log("=== WIN CONDITION MET ===");
            this.enabled = false;
            Invoke("NotifyWin", 1.0f);
        }
    }
    
    private void NotifyWin()
    {
        CancelInvoke();
        Debug.Log("YOU WIN!");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnLevelCompleted();
        }
    }

    // --- HỆ THỐNG UNDO (ĐÃ SỬA LỖI) ---

    public void BeginNewUndoStep()
    {
        currentUndoStep = new UndoStep();
    }

    public void AddMoveToCurrentStep(GridPiece piece, Vector2Int fromPos)
    {
        if (currentUndoStep != null)
        {
            currentUndoStep.AddMove(piece, fromPos);
        }
    }

    public void CommitUndoStep()
    {
        if (currentUndoStep != null && currentUndoStep.movesInThisTurn.Count > 0)
        {
            undoHistory.Push(currentUndoStep);
        }
        currentUndoStep = null;
    }

    public void DiscardUndoStep()
    {
        currentUndoStep = null;
    }

    // ✅ [SỬA LỖI] Hàm Undo chính - FIXED VERSION
    public void PerformUndo()
    {
        if (undoHistory.Count == 0 || isUndoing)
        {
            return;
        }

        isUndoing = true;
        Debug.Log("Performing Undo...");

        UndoStep lastStep = undoHistory.Pop();
        
        // ✅ BƯỚC 1: XÓA TẤT CẢ PIECES KHỎI DICTIONARY TRƯỚC
        // Để tránh xung đột khi nhiều piece undo cùng lúc
        foreach (PieceMove move in lastStep.movesInThisTurn)
        {
            if (move.piece == null) continue;
            
            Vector2Int currentPos = move.piece.gridPos;
            if (movingPieces.ContainsKey(currentPos))
            {
                movingPieces.Remove(currentPos);
            }
        }
        
        // ✅ BƯỚC 2: XỬ LÝ LOGIC VÀ THÊM LẠI VÀO DICTIONARY
        Sequence undoSequence = DOTween.Sequence();

        foreach (PieceMove move in lastStep.movesInThisTurn)
        {
            if (move.piece == null) continue;

            GridPiece piece = move.piece;
            Vector2Int undoToPos = move.fromPos; // Vị trí sẽ đi TỚI (vị trí gốc)
            Vector2Int currentPos = piece.gridPos; // Vị trí HIỆN TẠI (trước khi undo)

            // 1. Xử lý logic rời Goal (dùng currentPos)
            GridPiece groundAtCurrentPos = GetGroundPieceAt(currentPos);
            if (groundAtCurrentPos != null && groundAtCurrentPos.pieceType == GridPieceType.Goal)
            {
                if (piece.pieceType == GridPieceType.Player)
                {
                    (groundAtCurrentPos as GoalPiece).OnPlayerLeave();
                    (piece as PlayerGridController).ReactivatePlayer();
                }
            }

            // 2. ✅ THÊM PIECE VÀO VỊ TRÍ MỚI (đã xóa hết ở bước 1)
            movingPieces[undoToPos] = piece;

            // 3. Cập nhật state (gridPos) trên chính piece đó
            piece.gridPos = undoToPos;

            // 4. Lấy tween animation
            undoSequence.Join(piece.GetUndoAnimation(currentPos, undoToPos, undoMoveDuration));
        }

        // Sau khi TẤT CẢ animation hoàn thành
        undoSequence.OnComplete(() =>
        {
            Debug.Log("Undo animations complete. Re-checking equations.");
            CheckForEquations();
            isUndoing = false; // Mở khóa nút Undo
        });
    }

    // --- CÁC HÀM TIỆN ÍCH ---

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        Vector3 relativePos = worldPosition - gridOrigin;
        int x = Mathf.RoundToInt(relativePos.x / cellSize);
        int z = Mathf.RoundToInt(relativePos.z / cellSize);
        return new Vector2Int(x, z);
    }

    public Vector3 GridToWorld(Vector2Int gridPosition, float yLevel = 0)
    {
        return new Vector3(gridPosition.x * cellSize, yLevel, gridPosition.y * cellSize) + gridOrigin;
    }

    private void OnDestroy()
    {
        CancelInvoke();
        if (Instance == this) { Instance = null; }
    }

    private void OnDrawGizmos()
    {
        if (!showGrid) return;
        Gizmos.color = gridColor;
        Vector3 size = new Vector3(cellSize, 0.1f, cellSize) * 0.95f;
        Vector3 originOffset = new Vector3(gridOrigin.x, gridOrigin.y, gridOrigin.z);
        for (int x = gridMinX; x <= gridMaxX; x++)
        {
            for (int z = gridMinZ; z <= gridMaxZ; z++)
            {
                Vector3 center = originOffset + new Vector3(x * cellSize, 0, z * cellSize);
                Gizmos.DrawWireCube(center, size);
            }
        }
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(gridOrigin, 0.2f);
    }
}