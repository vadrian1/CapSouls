using UnityEngine;
using UnityEngine.InputSystem;

public class SwordAttack : MonoBehaviour
{
    public Animator swordAnimator;
    public Collider swordCollider;
    public float AttackDistance;
    public bool isPlayer = false;
    public float enemyAttackCooldown = 2.0f;
    public GameObject parent;
    bool isAttacking = false;
    bool frozen = false;
    Transform playerTrans;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        swordCollider.enabled = false;
        playerTrans = GameObject.Find("Player").GetComponent<Transform>();
        EventBus.Subscribe<freezeEvent>(_Freeze);
        EventBus.Subscribe<unfreezeEvent>(_Unfreeze);
    }

    // Update is called once per frame
    void Update()
    {
        if (frozen) return;
        if (isPlayer)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    swordAnimator.SetTrigger("Attack");
                }
        }
        else
        {
            if (UtilFuncs.FindDirectionToItem(transform, playerTrans).magnitude < AttackDistance && !isAttacking)
            {
                isAttacking = true;
                swordAnimator.SetTrigger("Attack");
                Invoke(nameof(ResetAttack), enemyAttackCooldown);
            }
        }
        
    }

    public void ResetAttack()
    {
        isAttacking = false;
    }

    public void EnableHitbox()
    {
        swordCollider.enabled = true;
    }


    public void DisableHitbox()
    {
        swordCollider.enabled = false;
    }

    public void _Freeze(freezeEvent fevent)
    {
        if (parent == fevent.gameObject) frozen = true;
    }

    public void _Unfreeze(unfreezeEvent fevent)
    {
        if (parent == fevent.gameObject) frozen = false;
    }
}
