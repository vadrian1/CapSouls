using UnityEngine;

public class BossAnimationTrigs : MonoBehaviour
{
    BossDashEvent dashE;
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
}
