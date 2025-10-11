using UnityEngine;

public class DisplayText : MonoBehaviour
{
    public GameObject textToShow;

    // Update is called once per frame

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            textToShow.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            textToShow.SetActive(false);
        }
    }
}
