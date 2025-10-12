using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            CheckpointManager.Instance.SetCheckpoint(transform.position);
        }
    }
}
