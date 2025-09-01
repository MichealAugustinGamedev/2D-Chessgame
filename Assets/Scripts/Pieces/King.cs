using System.Collections.Generic;

namespace Chess.Scripts.Core
{
    public class King : ChessPiece
    {
        public override List<(int, int, bool)> GetLegalMoves()
        {
            var moves = new List<(int, int, bool)>();
            int[,] dirs = {
                {+1,0},{-1,0},{0,+1},{0,-1},
                {+1,+1},{+1,-1},{-1,+1},{-1,-1}
            };

            for (int i = 0; i < dirs.GetLength(0); i++)
            {
                int r = row + dirs[i, 0];
                int c = col + dirs[i, 1];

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