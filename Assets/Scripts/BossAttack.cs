using UnityEngine;

public class BossAttack : MonoBehaviour
{
    public Animator BossSwordAnimator;

    public void DashAttack()
    {
        BossSwordAnimator.SetTrigger("BossDashAttack");
    }
}
