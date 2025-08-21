using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class BoardVisualizer : MonoBehaviour
{
    [Header("Piece/Player Colors")]
    public Color player1Color = Color.red;
    public Color player2Color = Color.yellow;

    [Header("Scene Setup")]
    public Transform discColumnsParent;

    private Renderer[,] pieceRenderers = new Renderer[6, 7];

    void Awake()
    {
        if (discColumnsParent == null)
        {
            Debug.LogError("FATAL: 'Disc Columns Parent' is not assigned in the Inspector!", this);
            this.enabled = false;
            return;
        }
        
        SetupBoard();
    }

    private void SetupBoard()
    {
        var allRenderers = discColumnsParent.GetComponentsInChildren<Renderer>(true);

        if (allRenderers.Length < 42)
        {
            Debug.LogError($"Error: Expected at least 42 pieces, but found only {allRenderers.Length} under {discColumnsParent.name}. Make sure all pieces are enabled.", this);
            return;
        }
        
        var columns = allRenderers.GroupBy(r => System.Math.Round(r.transform.position.x, 2))
                                  .OrderBy(g => g.Key)
                                  .ToList();

        if (columns.Count != 7)
        {
            Debug.LogError($"Error: Found pieces in {columns.Count} distinct columns, but expected 7. This can happen if pieces are not aligned correctly on the X-axis. The distinct X-positions found were: {string.Join(", ", columns.Select(g => g.Key))}", this);
            return;
        }

        for (int c = 0; c < columns.Count; c++)
        {
            var sortedPieces = columns[c].OrderByDescending(r => r.transform.position.y).ToList();

            for (int r = 0; r < sortedPieces.Count; r++)
            {
                if (r < 6)
                {
                    pieceRenderers[r, c] = sortedPieces[r];
                    pieceRenderers[r, c].enabled = false;
                }
            }
        }
        Debug.Log("BoardVisualizer setup complete. All 42 renderers have been found and organized.");
    }

    public void ShowPiece(int row, int column, int player)
    {
        if (row < 0 || row >= 6 || column < 0 || column >= 7) return;
        Renderer piece = pieceRenderers[row, column];
        if (piece != null)
        {
            piece.material.color = (player == 1) ? player1Color : player2Color;
            piece.enabled = true;
        }
    }

    public void ResetBoard()
    {
        for (int r = 0; r < 6; r++)
        {
            for (int c = 0; c < 7; c++)
            {
                if (pieceRenderers[r, c] != null)
                {
                    pieceRenderers[r, c].enabled = false;
                }
            }
        }
    }
}