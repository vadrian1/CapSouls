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
    bool frozen = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<hasHealth>();   
        healingPots = startingAmtOfPots;
        EventBus.Subscribe<freezeEvent>(_Freeze);
        EventBus.Subscribe<unfreezeEvent>(_Unfreeze);
        StartCoroutine(HealingListener());
    }

    IEnumerator HealingListener()
    {
        while (true)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame && healingPots > 0 && !frozen)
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
        healingParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        healingParticles.Play();
        EventBus.Publish(new freezeEvent(gameObject));
        yield return new WaitForSeconds(healingTime);
        EventBus.Publish(new unfreezeEvent(gameObject));
    }

    void _Freeze(freezeEvent pevent)
    {
        if (gameObject == pevent.gameObject) frozen = true;
    }

    void _Unfreeze(unfreezeEvent endevent)
    {
        if (gameObject == endevent.gameObject) frozen = false;
    }

    public int GetPots()
    {
        return healingPots;
    }

    public void ResetPots()
    {
        healingPots = startingAmtOfPots;
    }
}
