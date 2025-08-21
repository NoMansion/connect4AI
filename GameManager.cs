using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Connect4BaseAgent playerAgent1;
    public Connect4BaseAgent playerAgent2;

    public BoardVisualizer boardVisualizer;
    public UIManager uiManager;

    // --- NEW: Game State Flags ---
    private bool isReady = false; // Prevents the game from starting before the initial delay.
    private bool isFirstGameStarted = false; // Ensures the first game starts only once.

    private int[,] board = new int[6, 7];
    private int currentPlayer = 1;
    private bool gameActive = true;
    private bool isSwitchingTurn = false;

    private int redWins = 0;
    private int yellowWins = 0;
    private int gameCount = 0;

    void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
    }

    IEnumerator Start()
    {
        // Initialize the UI once at the very beginning
        if (uiManager != null)
        {
            uiManager.UpdateRedWins(redWins);
            uiManager.UpdateYellowWins(yellowWins);
            uiManager.UpdateGameCount(gameCount);
        }

        // Wait for 15 seconds
        yield return new WaitForSeconds(15f);

        // After the pause, unlock the game.
        isReady = true;
    }

    // --- NEW: Update method to start the first game ---
    void Update()
    {
        // This will run every frame, waiting for the game to be unlocked.
        if (isReady && !isFirstGameStarted)
        {
            // Set the flag to true so this only ever runs once.
            isFirstGameStarted = true;
            
            // Start the very first game.
            StartNewGame();
        }
    }

    public void StartNewGame()
    {
        gameCount++;
        if (uiManager != null)
        {
            uiManager.UpdateGameCount(gameCount);
        }

        board = new int[6, 7];
        currentPlayer = 1;
        gameActive = true;
        isSwitchingTurn = false;

        if (boardVisualizer != null)
        {
            boardVisualizer.ResetBoard();
        }

        playerAgent1.EndEpisode();
        playerAgent2.EndEpisode();

        playerAgent1.RequestDecision();
    }
    
    // --- MODIFIED: Added 'isReady' check ---
    public void AttemptMove(int column, Connect4BaseAgent agent)
    {
        // The game will ignore all moves until the initial 15-second pause is over.
        if (!isReady || !gameActive || !IsCorrectAgentTurn(agent) || isSwitchingTurn)
        {
            return;
        }

        int row = 5;
        while (row >= 0 && board[row, column] != 0)
        {
            row--;
        }
        board[row, column] = currentPlayer;

        if (boardVisualizer != null)
        {
            boardVisualizer.ShowPiece(row, column, currentPlayer);
        }

        if (CheckWin(row, column, currentPlayer))
        {
            agent.AddReward(1.0f);
            GetOpponent(agent).AddReward(-1.0f);
            EndGame(currentPlayer);
        }
        else if (IsBoardFull())
        {
            agent.AddReward(0.5f);
            GetOpponent(agent).AddReward(0.5f);
            EndGame(0);
        }
        else
        {
            StartCoroutine(SwitchPlayerAndRequestDecision());
        }
    }
    
    // --- NO CHANGES BELOW THIS LINE ---

    private void EndGame(int winner)
    {
        if (winner == 1)
        {
            redWins++;
            if (uiManager != null) uiManager.UpdateRedWins(redWins);
        }
        else if (winner == -1)
        {
            yellowWins++;
            if (uiManager != null) uiManager.UpdateYellowWins(yellowWins);
        }

        gameActive = false;
        playerAgent1.EndEpisode();
        playerAgent2.EndEpisode();
        StartCoroutine(ResetBoardAfterDelay());
    }

    private IEnumerator SwitchPlayerAndRequestDecision()
    {
        isSwitchingTurn = true;
        yield return new WaitForSeconds(1f);
        currentPlayer *= -1;
        
        if (currentPlayer == 1)
        {
            playerAgent1.RequestDecision();
        }
        else
        {
            playerAgent2.RequestDecision();
        }

        isSwitchingTurn = false;
    }

    public List<int> GetValidMoves()
    {
        List<int> validMoves = new List<int>();
        for (int c = 0; c < 7; c++)
        {
            if (board[0, c] == 0)
            {
                validMoves.Add(c);
            }
        }
        return validMoves;
    }

    private IEnumerator ResetBoardAfterDelay()
    {
        yield return new WaitForSeconds(1f);
        StartNewGame();
    }

    private bool CheckWin(int row, int col, int player)
    {
        return CheckDirection(row, col, player, 1, 0) ||
               CheckDirection(row, col, player, 0, 1) ||
               CheckDirection(row, col, player, 1, 1) ||
               CheckDirection(row, col, player, 1, -1);
    }

    private bool CheckDirection(int row, int col, int player, int dRow, int dCol)
    {
        int count = 1;
        for (int i = 1; i < 4; i++)
        {
            int r = row + dRow * i;
            int c = col + dCol * i;
            if (r < 0 || r >= 6 || c < 0 || c >= 7 || board[r, c] != player) break;
            count++;
        }
        for (int i = 1; i < 4; i++)
        {
            int r = row - dRow * i;
            int c = col - dCol * i;
            if (r < 0 || r >= 6 || c < 0 || c >= 7 || board[r, c] != player) break;
            count++;
        }
        return count >= 4;
    }
    
    private bool IsBoardFull()
    {
        for (int col = 0; col < 7; col++)
            if (board[0, col] == 0) return false;
        return true;
    }

    private bool IsCorrectAgentTurn(Connect4BaseAgent agent)
    {
        return (currentPlayer == 1 && agent == playerAgent1) || (currentPlayer == -1 && agent == playerAgent2);
    }
    
    public Connect4BaseAgent GetOpponent(Connect4BaseAgent agent)
    {
        return agent == playerAgent1 ? playerAgent2 : playerAgent1;
    }
    
    public int[,] GetBoardCopy()
    {
        return (int[,])board.Clone();
    }

    public int GetCurrentPlayer()
    {
        return currentPlayer;
    }
}