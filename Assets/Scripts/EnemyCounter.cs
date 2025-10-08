using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyCounter : MonoBehaviour
{
    public GameObject VictoryText;
    public float VictoryScreenLength = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VictoryText.SetActive(false);
        StartCoroutine(VictoryListener());
    }

    // Update is called once per frame
    //void Update()
    //{
    //    if (transform.childCount <= 0)
    //    {
    //        StartCoroutine
    //    }
    //}

    IEnumerator VictoryListener()
    {
        while(true)
        {
            if (transform.childCount <= 0)
                {
                    yield return StartCoroutine(VictoryScreen());
                }
            yield return null;
        }
        
    }

    IEnumerator VictoryScreen()
    {
        VictoryText.SetActive(true);
        yield return new WaitForSeconds(VictoryScreenLength);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
