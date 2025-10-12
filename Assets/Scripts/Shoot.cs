using UnityEngine;

public class Shoot : MonoBehaviour
{
    public int ENEMYSET = 1;
    public float timeBetweenShots;
    public bool activeOnStart = false;
    public float spaceAboveHead = 1.5f;
    public GameObject bulletFab;
    Animator anim;
    bool active = false;
    bool attacking = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        if (activeOnStart)
        {
            active = true;
        }
        EventBus.Subscribe<ActivateEnemies>(Activate);
    }

    // Update is called once per frame
    void Update()
    {
        if (active)
        {
            if (!attacking)
            {
                attacking = true;
                anim.SetTrigger("Shoot");
                Invoke(nameof(ResetAttack), timeBetweenShots);
            }
        }
    }

    void ResetAttack()
    {
        attacking = false;
    }

    void ShootBullet()
    {
        Instantiate(bulletFab, transform.position + new Vector3(0, spaceAboveHead, 0), transform.rotation);
    }

    void Activate(ActivateEnemies ae)
    {
        active = true;
    }
}
