using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScript : MonoBehaviour
{
    public GameObject LMDD;
    public GameObject KT;
    public TransitionScript TS;
    public AudioSource finishSound;

    void Start()
    {
        LMDD = GameObject.Find("LevelManagerDD");
        KT = GameObject.Find("KT");
        TS = KT.GetComponent<TransitionScript>();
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
        finishSound.Play();
        TS.StartCoroutine(TS.LevelEnd());
        
        LevelManager LM = LMDD.GetComponent<LevelManager>();
        int level = SceneManager.GetActiveScene().buildIndex;
        LM.UpdateLevels(level);

        yield return new WaitForSeconds(2.5f);
        SceneManager.LoadScene(0);
    }
}
