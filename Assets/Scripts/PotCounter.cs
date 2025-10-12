using UnityEngine;
using UnityEngine.UI;

public class PotCounter : MonoBehaviour
{
    HealingPot HealingPots;
    public int potRepresent;
    Image image;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        image = GetComponent<Image>();
        HealingPots = GameObject.Find("Player").GetComponent<HealingPot>();
    }
    // Update is called once per frame
    void Update()
    {
        if (HealingPots.GetPots() >= potRepresent)
        {
            image.enabled = true;
        }
        else
        {
            image.enabled = false;
        }
    }
}
