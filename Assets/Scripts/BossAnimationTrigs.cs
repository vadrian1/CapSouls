using UnityEngine;

public class BossAnimationTrigs : MonoBehaviour
{
    BossDashEvent dashE;

    public CapsuleCollider SwordCollider;
    public BoxCollider HiltCollider;
    public BoxCollider HandCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void triggerDashTeleport()
    {
        EventBus.Publish<BossDashEvent>(dashE);
    }

    public void activateHitboxes()
    {
        SwordCollider.enabled = true;
        HandCollider.enabled = true;
        HiltCollider.enabled = true;
    }

    public void deactivateHitboxes()
    {
        SwordCollider.enabled = false;
        HandCollider.enabled = false;
        HiltCollider.enabled = false;
    }
}
