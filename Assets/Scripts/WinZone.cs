
using UnityEngine;

public class WinZone : MonoBehaviour
{
    [Header("Win Screen")]
    public GameObject winPanel;

    private bool hasWon = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasWon)
            return;

        if (other.CompareTag("Player"))
        {
            hasWon = true;

            // Show the win screen
            winPanel.SetActive(true);

            // Stop the game
            Time.timeScale = 0f;
        }
    }
}

