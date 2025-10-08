using UnityEngine;

public static class UtilFuncs
{
    public static bool IsGrounded(Transform transform)
    {
        return Physics.Raycast(transform.position, -Vector3.up, 1.1f);
    }
}
