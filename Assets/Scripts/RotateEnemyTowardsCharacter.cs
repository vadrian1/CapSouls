using UnityEngine;

public class RotateEnemyTowardsCharacter : MonoBehaviour
{
    public float rotationSpeed = 45f;
    public bool rotate90 = false;

    Transform playerTransform;
    Transform bossTransform;
    Vector3 playerDirection;
    Quaternion targetRotation;
    Vector3 playerPosition;
    Vector3 bossPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = GameObject.Find("Player").GetComponent<Transform>();
        bossTransform = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        playerPosition = playerTransform.position;
        bossPosition = bossTransform.position;
        playerPosition.y = 0;
        bossPosition.y = 0;

        
        playerDirection = playerPosition - bossPosition;
        targetRotation = Quaternion.LookRotation(playerDirection);
        if (rotate90) targetRotation *= Quaternion.Euler(0, 90f, 0);
        bossTransform.rotation = Quaternion.RotateTowards(
            bossTransform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
            );
    }
}
