using UnityEngine;

public class OpenOnDodge : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EventBus.Subscribe<AttackDodged>(DeleteObject);
    }

    void DeleteObject(AttackDodged a)
    {
        Destroy(gameObject);
    }
}
