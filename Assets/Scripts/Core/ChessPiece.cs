using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core
{
    public abstract class ChessPiece : MonoBehaviour
    {
        [Header("Board Position")]
        public int row;
        public int col;

        [Header("Piece Info")]
        [SerializeField] protected bool isWhite = true;
        public bool IsWhite => isWhite;

        protected ChessBoardPlacementHandler board;

        protected virtual void Start()
        {
            board = ChessBoardPlacementHandler.Instance;

            var tile = board.GetTile(row, col);
            if (tile != null) transform.position = tile.transform.position;
        }

        public abstract List<(int, int, bool)> GetLegalMoves();

        protected bool InBounds(int r, int c)
        {
            return r >= 0 && r < 8 && c >= 0 && c < 8;
        }
    }
}
