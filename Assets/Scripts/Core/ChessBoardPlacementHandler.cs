using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core
{
    public class ChessBoardPlacementHandler : MonoBehaviour
    {
        public static ChessBoardPlacementHandler Instance { get; private set; }

        [Header("Board Setup")]
        [Tooltip("Assign 8 row parents (Row0 = bottom, Row7 = top)")]
        [SerializeField] private GameObject[] rowsArray = new GameObject[8];

        [Header("Highlight Prefabs")]
        [SerializeField] private GameObject greenHighlightPrefab;
        [SerializeField] private GameObject redHighlightPrefab;

        [Header("Game Settings")]
        public bool isWhiteTurn = true; // White starts first

        private GameObject[,] boardTiles;
        private readonly List<GameObject> highlights = new List<GameObject>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            GenerateBoardArray();
        }

        private void GenerateBoardArray()
        {
            boardTiles = new GameObject[8, 8];
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    boardTiles[r, c] = rowsArray[r].transform.GetChild(c).gameObject;
                }
            }
        }

        public GameObject GetTile(int row, int col)
        {
            if (row < 0 || row >= 8 || col < 0 || col >= 8)
                return null;
            return boardTiles[row, col];
        }

        public GameObject Highlight(int row, int col)
        {
            var tile = GetTile(row, col);
            if (tile == null) return null;

        
            bool hasEnemyPiece = false;
            var piece = GetPieceAt(row, col);
            if (piece != null)
            {
               
                hasEnemyPiece = (piece.IsWhite != isWhiteTurn);
            }

            GameObject prefab = hasEnemyPiece ? redHighlightPrefab : greenHighlightPrefab;
            if (prefab == null) return null;

            var h = Instantiate(prefab, tile.transform.position, Quaternion.identity, tile.transform);

           
            var components = h.GetComponents<MonoBehaviour>();
            foreach (var comp in components)
            {
                if (comp == null || comp is Transform)
                {
                    continue;
                }
                Destroy(comp);
            }

            highlights.Add(h);
            return h;
        }

        public void ClearHighlights()
        {
            foreach (var h in highlights)
            {
                if (h != null) Destroy(h);
            }
            highlights.Clear();
        }

        public ChessPiece GetPieceAt(int row, int col)
        {
            var allPieces = FindObjectsOfType<ChessPiece>();
            foreach (var piece in allPieces)
            {
                if (piece.row == row && piece.col == col)
                    return piece;
            }
            return null;
        }

        public void SwitchTurn()
        {
            isWhiteTurn = !isWhiteTurn;
            Debug.Log($"Now it's {(isWhiteTurn ? "White" : "Black")}'s turn");
        }
    }
}