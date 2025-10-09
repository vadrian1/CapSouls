using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

struct BossDashEvent
{
    int id;
}

public class BossLogic : MonoBehaviour
{
    public float dashAttackDistanceMin = 25f;
    public float distanceToPlayerAfterDash = 10f;
    public BossAttack AttackSet;

    Transform playerTransform;
    Transform bossTransform;
    Vector3 directionToPlayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = GameObject.Find("Player").GetComponent<Transform>();
        bossTransform = GetComponent<Transform>();
        EventBus.Subscribe<BossDashEvent>(_TeleportBoss);
        StartCoroutine(AttackLogicLoop());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator AttackLogicLoop()
    {
        while (true)
        {
            directionToPlayer = UtilFuncs.FindDirectionToItem(playerTransform, bossTransform);
            if (directionToPlayer.magnitude > dashAttackDistanceMin )
            {
                yield return StartCoroutine(doDashAttack());
            }

            yield return null;
        }
    }

    IEnumerator doDashAttack()
    {
        AttackSet.DashAttack();
        yield return new WaitForSeconds(1f);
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
}
