using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 checkpointPosition;

    void Start()
    {
        // Default spawn (starting position)
        checkpointPosition = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        // When touching checkpoint
        if (other.CompareTag("Checkpoint"))
        {
            checkpointPosition = other.transform.position;
            Debug.Log("Checkpoint Saved!");
        }

        // When touching death zone
        if (other.CompareTag("DeathZone"))
        {
            Respawn();
        }
    }

    void Respawn()
    {
        transform.position = checkpointPosition;
        Debug.Log("Respawned!");
    }
}