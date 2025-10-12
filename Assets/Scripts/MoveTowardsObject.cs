using Unity.VisualScripting;
using UnityEngine;

public class MoveTowardsObject : MonoBehaviour
{
    public Transform followTarget;
    public float movementSpeed = 1f;
    public float followRange;
    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        followTarget = GameObject.Find("Player").GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log(UtilFuncs.FindDirectionToItem(transform, followTarget.transform).magnitude);
        if (UtilFuncs.FindDirectionToItem(transform, followTarget.transform).magnitude > followRange)
        {
            // rb.linearVelocity = Vector3.zero;
            return;
        }
        Vector3 targetPos = followTarget.position;
        targetPos.y = transform.position.y;
        Vector3 moveDirection = targetPos - transform.position;
        moveDirection.Normalize();

        // Debug.Log(moveDirection * movementSpeed *  Time.deltaTime);
        rb.linearVelocity = moveDirection * movementSpeed * Time.deltaTime;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, followRange);
    }
}
