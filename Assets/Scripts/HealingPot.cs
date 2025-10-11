using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class HealingPot : MonoBehaviour
{
    hasHealth health;
    public int startingAmtOfPots;
    public int healingAmt;
    public float healingTime;
    public ParticleSystem healingParticles;
    int healingPots;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<hasHealth>();   
        healingPots = startingAmtOfPots;
        StartCoroutine(HealingListener());
    }

    IEnumerator HealingListener()
    {
        while (true)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame && healingPots > 0)
            {
                yield return StartCoroutine(HealingAnim());
            }

            yield return null;
        }
    }

    IEnumerator HealingAnim()
    {
        healingPots -= 1;
        Debug.Log("Consuming Healing Pot");
        health.heal(healingAmt);
        healingParticles.Play();
        yield return new WaitForSeconds(healingTime);
    }
}
