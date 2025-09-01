using System.Collections.Generic;

namespace Chess.Scripts.Core
{
    public class Knight : ChessPiece
    {
        public override List<(int, int, bool)> GetLegalMoves()
        {
            var moves = new List<(int, int, bool)>();
            int[,] jumps = {
                {+2,+1},{+2,-1},{-2,+1},{-2,-1},
                {+1,+2},{+1,-2},{-1,+2},{-1,-2}
            };

            for (int i = 0; i < jumps.GetLength(0); i++)
            {
                int r = row + jumps[i, 0];
                int c = col + jumps[i, 1];

                if (InBounds(r, c))
                {
                    var pieceAtTarget = ChessBoardPlacementHandler.Instance.GetPieceAt(r, c);

                    if (pieceAtTarget == null)
                    {
                         
                        moves.Add((r, c, false));
                    }
                    else if (pieceAtTarget.IsWhite != IsWhite)
                    {
                        
                        moves.Add((r, c, true));
                    }
                     
                }
            }
            return moves;
        }
    }
}