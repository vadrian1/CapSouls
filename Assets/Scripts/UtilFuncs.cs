using Unity.VisualScripting;
using UnityEngine;

public static class UtilFuncs
{
    public static bool IsGrounded(Transform transform)
    {
        return Physics.Raycast(transform.position, -Vector3.up, 1.1f);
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
