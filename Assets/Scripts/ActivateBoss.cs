using UnityEngine;

public class ActivateBoss : MonoBehaviour
{
    public GameObject BossHealthBar;
    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            BossHealthBar.SetActive(true);
            GameObject.Find("Boss").GetComponent<BossLogic>().ActivateBoss();
        }
    }
}
