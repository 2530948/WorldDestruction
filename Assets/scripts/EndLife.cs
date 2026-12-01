using UnityEngine;

public class EndLife : MonoBehaviour
{
    public string TagOfDestroyer;
    public PlayerPlatform player;
    public GameObject lastLife;

    private bool gameEnded = false;

    private void Update()
    {
        if (!gameEnded && lastLife == null)
        {
            gameEnded = true;

            if (player != null)
            {
                player.StopMovement();
                Debug.Log("FINAL LIFE LOST - PLAYER STOPPED");
            }
            else
            {
                Debug.LogError("Player reference is missing!");
            }
        }
    }
}
