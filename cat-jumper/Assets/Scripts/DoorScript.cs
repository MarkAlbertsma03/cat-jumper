using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScript : MonoBehaviour
{
    public void OnTriggerEnter(Collider collider)
    {
        if (gameObject.CompareTag("Activated"))
        {
            collider.gameObject.SetActive(false);
            gameObject.tag = "Untagged";
            StartCoroutine(LoadMainMenu());
        }
    }

    private IEnumerator LoadMainMenu()
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(0);
    }
}
