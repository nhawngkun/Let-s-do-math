using UnityEngine;

public class WallPiece : GridPiece
{
    protected override void Start()
    {
        pieceType = GridPieceType.Wall;
        base.Start();
    }
}
