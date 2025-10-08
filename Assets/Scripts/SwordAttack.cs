using UnityEngine;
using UnityEngine.InputSystem;

public class SwordAttack : MonoBehaviour
{
    public Animator swordAnimator;
    public Collider swordCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        swordCollider.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            swordAnimator.SetTrigger("Attack");
        }
    }

    public void EnableHitbox()
    {
        swordCollider.enabled = true;
    }


    public void DisableHitbox()
    {
        swordCollider.enabled = false;
    }
}
