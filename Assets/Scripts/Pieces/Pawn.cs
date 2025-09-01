using System.Collections.Generic;

namespace Chess.Scripts.Core
{
    public class Pawn : ChessPiece
    {
        public override List<(int, int, bool)> GetLegalMoves()
        {
            var moves = new List<(int, int, bool)>();
            int dir = IsWhite ? +1 : -1;

            
            int f1r = row + dir;
            if (InBounds(f1r, col))
            {
                 
                var pieceAtTarget = ChessBoardPlacementHandler.Instance.GetPieceAt(f1r, col);
                if (pieceAtTarget == null)
                {
                    moves.Add((f1r, col, false));
                }
            }

             
            if ((IsWhite && row == 1) || (!IsWhite && row == 6))
            {
                int f2r = row + 2 * dir;
                int intermediateRow = row + dir;

                 
                if (InBounds(f2r, col) &&
                    ChessBoardPlacementHandler.Instance.GetPieceAt(intermediateRow, col) == null &&
                    ChessBoardPlacementHandler.Instance.GetPieceAt(f2r, col) == null)
                {
                    moves.Add((f2r, col, false));
                }
            }

             
            int[] dc = { -1, +1 };
            foreach (var d in dc)
            {
                int cr = row + dir, cc = col + d;
                if (InBounds(cr, cc))
                {
                    var pieceAtTarget = ChessBoardPlacementHandler.Instance.GetPieceAt(cr, cc);
                    if (pieceAtTarget != null && pieceAtTarget.IsWhite != IsWhite)
                    {
                        moves.Add((cr, cc, true));
                    }
                }
            }

            return moves;
        }
    }
}