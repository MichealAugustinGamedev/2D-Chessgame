using System.Collections.Generic;

namespace Chess.Scripts.Core
{
    public class Queen : ChessPiece
    {
        public override List<(int, int, bool)> GetLegalMoves()
        {
            var moves = new List<(int, int, bool)>();

          
            AddSlide(moves, +1, 0); AddSlide(moves, -1, 0);
            AddSlide(moves, 0, +1); AddSlide(moves, 0, -1);

             
            AddSlide(moves, +1, +1); AddSlide(moves, +1, -1);
            AddSlide(moves, -1, +1); AddSlide(moves, -1, -1);

            return moves;
        }

        private void AddSlide(List<(int, int, bool)> list, int dr, int dc)
        {
            int r = row + dr, c = col + dc;
            while (InBounds(r, c))
            {
                var pieceAtTarget = ChessBoardPlacementHandler.Instance.GetPieceAt(r, c);
                if (pieceAtTarget == null)
                {
                     
                    list.Add((r, c, false));
                }
                else
                {
                     
                    if (pieceAtTarget.IsWhite != IsWhite)
                    {
                        list.Add((r, c, true));  
                    }
                    break;  
                }
                r += dr; c += dc;
            }
        }
    }
}