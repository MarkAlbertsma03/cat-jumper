using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScript : MonoBehaviour
{
    public GameObject LMDD;

    void Start()
    {
        LMDD = GameObject.Find("LevelManagerDD");
    }

    public void OnTriggerEnter(Collider collider)
    {
        if (gameObject.CompareTag("Activated"))
        {
            collider.gameObject.SetActive(false);
            StartCoroutine(LevelClear());
        }
    }

    private IEnumerator LevelClear()
    {
        LevelManager LM = LMDD.GetComponent<LevelManager>();
        int level = SceneManager.GetActiveScene().buildIndex;
        LM.UpdateLevels(level);

        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(0);
    }
}
