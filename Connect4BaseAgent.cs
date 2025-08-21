using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using System.Collections.Generic;
using System.Linq; // Add this for LINQ

public abstract class Connect4BaseAgent : Agent
{
    public int playerValue;

    public override void CollectObservations(VectorSensor sensor)
    {
        int[,] board = GameManager.Instance.GetBoardCopy();
        int perspective = playerValue;

        for (int row = 0; row < 6; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                sensor.AddObservation(board[row, col] * perspective);
            }
        }
    }

    public override void WriteDiscreteActionMask(IDiscreteActionMask actionMask)
    {
        List<int> validMoves = GameManager.Instance.GetValidMoves();

        for (int i = 0; i < 7; i++)
        {
            if (!validMoves.Contains(i))
            {
                actionMask.SetActionEnabled(0, i, false);
            }
        }
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        int column = actions.DiscreteActions[0];
        GameManager.Instance.AttemptMove(column, this);
    }

    /// <summary>
    /// Heuristic for player-controlled testing.
    /// This now correctly selects a random VALID move.
    /// </summary>
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        // Get the list of currently valid moves.
        List<int> validMoves = GameManager.Instance.GetValidMoves();
        
        if (validMoves.Count > 0)
        {
            // Pick a random index from the list of valid moves.
            int randomIndex = Random.Range(0, validMoves.Count);
            
            // Assign the chosen valid move to the action buffer.
            actionsOut.DiscreteActions.Array[0] = validMoves[randomIndex];
        }
    }
}