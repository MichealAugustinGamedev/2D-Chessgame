using UnityEngine;

namespace Chess.Scripts.Core
{
    [RequireComponent(typeof(ChessPiece))]
    public class ChessPieceController : MonoBehaviour
    {
        private ChessPiece piece;
        private bool isSelected = false;
        private GameObject[] moveIndicators;

        private void Awake()
        {
            piece = GetComponent<ChessPiece>();
        }

        private void OnMouseDown()
        {
            // Check if it's this piece's turn
            if (piece.IsWhite != ChessBoardPlacementHandler.Instance.isWhiteTurn)
                return;

            
            if (isSelected)
            {
                ClearSelection();
                return;
            }

         
            var allPieces = FindObjectsOfType<ChessPieceController>();
            foreach (var p in allPieces)
            {
                p.ClearSelection();
            }

            
            var moves = piece.GetLegalMoves();
            moveIndicators = new GameObject[moves.Count];

            for (int i = 0; i < moves.Count; i++)
            {
                var move = moves[i];
                GameObject highlight = ChessBoardPlacementHandler.Instance.Highlight(move.Item1, move.Item2);

                if (highlight != null)
                {
                    moveIndicators[i] = highlight;

                   
                    var highlightController = highlight.AddComponent<MoveHighlightController>();
                    highlightController.Setup(move.Item1, move.Item2, move.Item3, this);
                }
            }

            isSelected = true;
        }

        public void MoveTo(int targetRow, int targetCol, bool isCapture)
        {
            
            if (isCapture)
            {
                ChessPiece targetPiece = ChessBoardPlacementHandler.Instance.GetPieceAt(targetRow, targetCol);
                if (targetPiece != null && targetPiece.IsWhite != piece.IsWhite)
                {
                    Destroy(targetPiece.gameObject);
                }
            }

           
            piece.row = targetRow;
            piece.col = targetCol;

            // Move piece to new position
            var tile = ChessBoardPlacementHandler.Instance.GetTile(targetRow, targetCol);
            if (tile != null)
            {
                transform.position = tile.transform.position + Vector3.up * 0.1f;
            }

           
            ChessBoardPlacementHandler.Instance.SwitchTurn();

            
            ClearSelection();
        }

        public void ClearSelection()
        {
            ChessBoardPlacementHandler.Instance.ClearHighlights();
            isSelected = false;
            moveIndicators = null;
        }
    }
}