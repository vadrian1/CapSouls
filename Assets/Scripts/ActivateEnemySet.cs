using UnityEngine;

public class ActivateEnemySet : MonoBehaviour
{
    public int EnemySetToActivate;
    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            EventBus.Publish<ActivateEnemies>(new ActivateEnemies(EnemySetToActivate));
        }
    }
}
