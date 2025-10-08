using TMPro;
using UnityEngine;

public class VelocityDisplay : MonoBehaviour
{
    public PlayerMovement playerObject;
    private TextMeshProUGUI tmpElement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tmpElement = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        tmpElement.text = "Velocity: " + playerObject.getHorizontalVelocityMag().ToString("F2");
    }
}
