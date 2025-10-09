using System.Collections;
using UnityEngine;

public class AnimatorStartupFix : MonoBehaviour
{
    IEnumerator Start()
    {
        var a = GetComponent<Animator>();
        if (a == null) yield break;
        // Wait one frame so physics & initialisation run
        yield return null;
        a.Rebind();      // rebind animator -> forces internal mapping
        a.Update(0f);    // sample the animator immediately
    }
}
