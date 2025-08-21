using UnityEngine;
using TMPro; // Use the TextMeshPro namespace instead of UnityEngine.UI

public class UIManager : MonoBehaviour
{
    [Header("Text Elements")]
    // Change the variable type from 'Text' to 'TextMeshProUGUI'
    public TextMeshProUGUI redWinsText;
    public TextMeshProUGUI yellowWinsText;
    public TextMeshProUGUI gameCountText;

    /// <summary>
    /// Updates the display for the red player's win count.
    /// </summary>
    public void UpdateRedWins(int count)
    {
        if (redWinsText != null)
        {
            redWinsText.text = "Red Wins: " + count;
        }
    }

    /// <summary>
    /// Updates the display for the yellow player's win count.
    /// </summary>
    public void UpdateYellowWins(int count)
    {
        if (yellowWinsText != null)
        {
            yellowWinsText.text = "Yellow Wins: " + count;
        }
    }

    /// <summary>
    /// Updates the display for the current game number.
    /// </summary>
    public void UpdateGameCount(int count)
    {
        if (gameCountText != null)
        {
            gameCountText.text = "Game: " + count;
        }
    }
}