//Generawted by AI
using UnityEngine;

public class FallZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerRespawn playerRespawn =
            other.GetComponent<PlayerRespawn>();

        if (playerRespawn == null)
        {
            playerRespawn =
                other.GetComponentInParent<PlayerRespawn>();
        }

        if (playerRespawn == null)
        {
            Debug.LogError(
                "FallZone: PlayerRespawn component not found."
            );

            return;
        }

        playerRespawn.Respawn();
    }
}
