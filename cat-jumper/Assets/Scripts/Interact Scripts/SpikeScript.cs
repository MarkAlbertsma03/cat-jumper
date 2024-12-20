using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SpikeScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider collider)
    {
        collider.gameObject.SetActive(false);
        StartCoroutine(KillRoutine(1f));
    }

    private IEnumerator KillRoutine(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}
