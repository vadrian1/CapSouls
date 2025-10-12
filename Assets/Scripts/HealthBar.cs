using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public RectTransform healthDisplay;
    public hasHealth health;
    public bool forPlayer = false;
    float healthBarWidth;
    int currHealth;
    float ratio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (forPlayer)
        {
            health = GameObject.Find("Player").GetComponent<hasHealth>();
        }
        RectTransform rect = GetComponent<RectTransform>();
        healthBarWidth = rect.rect.width;
    }

    // Update is called once per frame
    void Update()
    {
        currHealth = health.getHealth();
        ratio = (float)currHealth / (float)health.getMaxHealth();

        // Debug.Log(currHealth);
        healthDisplay.sizeDelta = new Vector2(healthBarWidth * ratio, 20);
    }
}
