using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;
    private Vector3 lastCheckpoint;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // survives scene reload
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetCheckpoint(Vector3 position)
    {
        lastCheckpoint = position;
        Debug.Log("Checkpoint set: " + position);
    }

    public Vector3 GetCheckpoint()
    {
        return lastCheckpoint;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // When scene reloads, move player to checkpoint
        if (lastCheckpoint != Vector3.zero)
        {
            GameObject player = GameObject.Find("Player");
            if (player != null)
                player.transform.position = lastCheckpoint;
        }
    }
}
