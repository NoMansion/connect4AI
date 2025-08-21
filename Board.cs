using UnityEngine;

public class Connect4Board : MonoBehaviour
{
    private int[,] board = new int[6, 7];

    public void ClearBoard()
    {
        for (int r = 0; r < 6; r++)
            for (int c = 0; c < 7; c++)
                board[r, c] = 0;
    }

    public bool IsValidMove(int col)
    {
        return board[0, col] == 0;
    }

    public int PlacePiece(int col, int player)
    {
        for (int r = 5; r >= 0; r--)
        {
            if (board[r, col] == 0)
            {
                board[r, col] = player;
                return r;
            }
        }
        return -1;
    }

    public int[,] GetBoardState()
    {
        return board;
    }

    public bool IsBoardFull()
    {
        for (int c = 0; c < 7; c++)
            if (board[0, c] == 0) return false;
        return true;
    }

    public bool CheckWin(int row, int col, int player)
    {
        return CountConnected(row, col, 1, 0, player) + CountConnected(row, col, -1, 0, player) > 2 ||
               CountConnected(row, col, 0, 1, player) + CountConnected(row, col, 0, -1, player) > 2 ||
               CountConnected(row, col, 1, 1, player) + CountConnected(row, col, -1, -1, player) > 2 ||
               CountConnected(row, col, 1, -1, player) + CountConnected(row, col, -1, 1, player) > 2;
    }

    private int CountConnected(int r, int c, int dr, int dc, int player)
    {
        int count = 0;
        for (int i = 1; i < 4; i++)
        {
            int nr = r + dr * i;
            int nc = c + dc * i;
            if (nr < 0 || nr >= 6 || nc < 0 || nc >= 7 || board[nr, nc] != player)
                break;
            count++;
        }
        return count;
    }
}
