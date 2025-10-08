using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetLevel : MonoBehaviour
{
    private Transform playerLoc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerLoc = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerLoc.position.y < -5f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
