using UnityEngine;

public class ColorChanger : MonoBehaviour
{

    public Color endColor;
    public float startColorChange;
    public float endColorChange;

    Color initColor;
    Renderer matRenderer;
    Rigidbody rb;
    void Start()
    {
        matRenderer = GetComponent<Renderer>();
        initColor = matRenderer.material.color;
        rb = transform.parent.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 linVelocity = rb.linearVelocity;
        linVelocity.y = 0;
        float colorProgress = 0;
        if (linVelocity.magnitude < startColorChange)
        {
            colorProgress = 0;
        }
        else if (linVelocity.magnitude > endColorChange)
        {
            colorProgress = 1;
        }
        else
        {
            colorProgress = (linVelocity.magnitude - startColorChange) / (endColorChange - startColorChange);
        }
        matRenderer.material.color = Color.Lerp(initColor, endColor, colorProgress);
    }
}
