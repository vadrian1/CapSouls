using Unity.VisualScripting;
using UnityEngine;

public class MoveTowardsObject : MonoBehaviour
{
    public Transform followTarget;
    public float movementSpeed = 1f;
    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 targetPos = followTarget.position;
        targetPos.y = transform.position.y;
        Vector3 moveDirection = targetPos - transform.position;
        moveDirection.Normalize();

        // print(moveDirection * movementSpeed *  Time.deltaTime);
        rb.linearVelocity = moveDirection * movementSpeed * Time.deltaTime;
    }
}
