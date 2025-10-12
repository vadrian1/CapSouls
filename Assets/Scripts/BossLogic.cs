using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

struct BossDashEvent
{
    int id;
}

public enum BossAttackType
{
    None,
    Dash,
    Thrust,
    SideSide,
    Sweep,
    Overhead,
    Spin
}

public class BossLogic : MonoBehaviour
{
    public float updateCycle = .25f;
    public bool passive = false;        
    public float movementSpeed;
    public float dashAttackDistanceMin = 25f;
    public float maxDistance = 20f;
    public float mediumDistance = 17.5f;
    public float close = 10f;
    public float superClose = 6.5f;
    public float distanceToPlayerAfterDash = 10f;
    public float backwardsDashPower;
    public Animator bossAnims;
    bool active = false;
    
    
    
    Rigidbody bossRb;
    Transform playerTransform;
    Transform bossTransform;
    Vector3 directionToPlayer;
    bool isAttacking = false;
    float attackChance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = GameObject.Find("Player").GetComponent<Transform>();
        bossTransform = GetComponent<Transform>();
        EventBus.Subscribe<BossDashEvent>(_TeleportBoss);
        bossRb = GetComponent<Rigidbody>();
        StartCoroutine(AIAttackLoop());
    }

    // Update is called once per frame
    void Update()
    {
        if (!active) return;
        directionToPlayer = UtilFuncs.FindDirectionToItem(playerTransform, bossTransform);
        if(isAttacking)
        {
            return;
        }
        WalkTowardsPlayer();
    }

    IEnumerator AIAttackLoop()
    {
        while (true)
        {
            if (!active)
            {
                yield return null;
                continue;
            }
            yield return new WaitForSeconds(updateCycle);
            if (passive)
            {
                continue;
            }

            attackChance = Random.value;
            if (directionToPlayer.magnitude > dashAttackDistanceMin)
            {
                if (attackChance < .2f) AttackLogic(BossAttackType.Dash);
            }   // Dash Attack
            else if (directionToPlayer.magnitude > mediumDistance)
            {
                if (attackChance < .4f) AttackLogic(BossAttackType.Thrust);
            }
            else if (directionToPlayer.magnitude > close)
            {
                if (attackChance < 0.025f) AttackLogic(BossAttackType.Overhead);
                else if (attackChance < .175f) AttackLogic(BossAttackType.Sweep);
                else if (attackChance < .25f) AttackLogic(BossAttackType.SideSide);
                else if (attackChance < .3f) dashBackwards();
            }
            else if (directionToPlayer.magnitude > superClose)
            {
                if (attackChance < .5f) AttackLogic(BossAttackType.Overhead);
                else if (attackChance < .7f) dashBackwards();
            }
            else if (directionToPlayer.magnitude < superClose)
            {
                if (attackChance < .85f) AttackLogic(BossAttackType.Spin);
                else dashBackwards();
            }
        }
    }

    void _TeleportBoss(BossDashEvent e)
    {
        float currDistance = directionToPlayer.magnitude;
        float targetDistance = currDistance - distanceToPlayerAfterDash;

        float ratio = targetDistance / currDistance;
        Vector3 newDirection = directionToPlayer * ratio;
        Vector3 targetDestination = bossTransform.position + newDirection;
        newDirection.y = bossTransform.position.y;

        bossTransform.position = targetDestination;
    }

    void WalkTowardsPlayer()
    {
        bossRb.linearVelocity = directionToPlayer.normalized * movementSpeed * Time.deltaTime;
    }

    void dashBackwards()
    {
        Debug.Log("Boss Dash Backwards");

        Vector3 backwardsDir = -transform.forward;
        backwardsDir.y = 0;
        backwardsDir.Normalize();

        bossRb.AddForce(backwardsDir * backwardsDashPower, ForceMode.Impulse);
    }

    void AttackLogic(BossAttackType typeAttack)
    {
        switch (typeAttack)
        {
            case BossAttackType.Dash:
                bossAnims.SetTrigger("Dash");
                break;
            case BossAttackType.Spin:
                bossAnims.SetTrigger("Spin");
                break;
            case BossAttackType.Thrust:
                bossAnims.SetTrigger("Thrust");
                break;
            case BossAttackType.Sweep:
                bossAnims.SetTrigger("Sweep");
                break;
            case BossAttackType.SideSide:
                bossAnims.SetTrigger("Side2Side");
                break;
            case BossAttackType.Overhead:
                bossAnims.SetTrigger("Overhead");
                break;
        }

        float attackAnimLength = bossAnims.GetCurrentAnimatorStateInfo(0).length;
        isAttacking = true;
        if(typeAttack == BossAttackType.Thrust)
        {
            chainSideToSide();
        }
        if(typeAttack == BossAttackType.Sweep)
        {
            chainSweep();
        }
        else
        {
            Invoke(nameof(resetAttack), attackAnimLength);
        }

            
    }

    void resetAttack()
    {
        isAttacking = false;
    }
    
    void chainSideToSide()
    {
        if (directionToPlayer.magnitude > mediumDistance)
        {
            if ( Random.value <= .2f)
            {
                bossAnims.SetTrigger("ThrustToSide");
                Invoke(nameof(resetAttack), 2.5f);
                return;
            }
        }
        else
        {
            if ( Random.value <= .9f)
            {
                bossAnims.SetTrigger("ThrustToSide");
                Invoke(nameof(resetAttack), 2.5f);
                return;
            }
        }
        float attackAnimLength = bossAnims.GetCurrentAnimatorStateInfo(0).length;
        Invoke(nameof(resetAttack), attackAnimLength);
    }

    void chainSweep()
    {
        if (Random.value < 0.8f)
        {
            bossAnims.SetTrigger("SweepToOverhead");
            Invoke(nameof(resetAttack), 1.4f);
        }
        else
        {
            float attackAnimLength = bossAnims.GetCurrentAnimatorStateInfo(0).length;
            Invoke(nameof(resetAttack), attackAnimLength);
        }
    }

    public void ActivateBoss()
    {
        active = true;
    }

    void OnDrawGizmosSelected ()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, dashAttackDistanceMin);
        Gizmos.DrawWireSphere(transform.position, maxDistance);
        Gizmos.DrawWireSphere(transform.position, mediumDistance);
        Gizmos.DrawWireSphere(transform.position, close);
        Gizmos.DrawWireSphere(transform.position, superClose);

    }
}
