using Unity.VisualScripting;
using UnityEngine;

public static class UtilFuncs
{
    public static bool IsGrounded(Transform transform)
    {
        return Physics.Raycast(transform.position, -Vector3.up, 1.1f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    public static Vector3 FindDirectionToItem(Transform transform1, Transform transform2)
    {
        // Purely Horizontal Position
        Vector3 position1 = transform1.position;
        Vector3 position2 = transform2.position;
        position1.y = 0;
        position2.y = 0;

        return position1 - position2;
    }
}

struct PlayerHitEvent
{
    public float iFrameTime;
    public int damage;
}
public class freezeEvent
{
    public GameObject gameObject;
    public freezeEvent(GameObject gameObject) { this.gameObject = gameObject; }
}
public class unfreezeEvent
{
    public GameObject gameObject;
    public unfreezeEvent(GameObject gameObject) { this.gameObject=gameObject; }
}

public class AttackDodged
{

}

public class ActivateEnemies
{
    public int setOfEnemies;
    public ActivateEnemies(int set) { setOfEnemies = set; }
}