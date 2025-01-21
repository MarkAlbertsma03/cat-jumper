using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TrapSpikes : MonoBehaviour
{
    private Vector3 popup = new Vector3(0f,0.15f,0f);
    private void OnTriggerEnter(Collider collider)
    {
        collider.gameObject.SetActive(false);
        StartCoroutine(KillRoutine(1f));
        transform.position += popup;
    }
    private IEnumerator KillRoutine(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}

