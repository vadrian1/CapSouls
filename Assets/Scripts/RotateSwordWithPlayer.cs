using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class RotateSwordWithPlayer : MonoBehaviour
{
    public Transform camTransform;

    private void Update()
    {
        Vector3 Forward = camTransform.forward;
        Forward.y = 0;
        transform.rotation = Quaternion.LookRotation(Forward) * Quaternion.Euler(0, 90f, 0f);
    }
}
