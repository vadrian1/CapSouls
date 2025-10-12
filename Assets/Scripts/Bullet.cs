using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float BulletSpeed = 2500f;
    Vector3 playerPos;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerPos = GameObject.Find("Player").GetComponent<Transform>().position;
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = (playerPos - transform.position).normalized * BulletSpeed;
    }
    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
    }
}
