using UnityEngine;

namespace Chess.Scripts.Core
{
    public class MoveHighlightController : MonoBehaviour
    {
        private int targetRow;
        private int targetCol;
        private bool isCapture;
        private ChessPieceController pieceController;

        public void Setup(int row, int col, bool capture, ChessPieceController controller)
        {
            targetRow = row;
            targetCol = col;
            isCapture = capture;
            pieceController = controller;
        }

        private void OnMouseDown()
        {
            if (pieceController != null)
            {
                pieceController.MoveTo(targetRow, targetCol, isCapture);
            }
        }
    }
}