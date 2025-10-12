using System.Collections;
using TMPro;
using UnityEngine;

public class RefillCheckpoint : MonoBehaviour
{
    bool thisCheckpoint = false;
    public Color textCol;
    public Color transparent;

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player" && !thisCheckpoint)
        {
            CheckpointManager.Instance.SetCheckpoint(transform.position);
            other.GetComponent<HealingPot>().ResetPots();
            other.GetComponent<hasHealth>().heal(100);
            StartCoroutine(CheckpointText());
        }
    }

    IEnumerator CheckpointText()
    {
        GameObject checkpointtext = GameObject.FindGameObjectWithTag("CheckpointText");
        TextMeshProUGUI text = checkpointtext.GetComponent<TextMeshProUGUI>();
        text.color = textCol;
        yield return new WaitForSeconds(1f);
        float initTime = Time.time;
        float progress = 0f;
        while (progress < 1.0f)
        {
            progress = (Time.time - initTime) / 2f;
            text.color = Color.Lerp(textCol, transparent, progress);
            yield return null;
        }

        text.color = transparent;
    }

    private void Update()
    {
        if (CheckpointManager.Instance.GetCheckpoint() == transform.position)
        {
            thisCheckpoint = true;
        }
        else
        {
            thisCheckpoint = false;
        }
    }
}
