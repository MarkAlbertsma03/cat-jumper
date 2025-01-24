using UnityEngine;

public class SpikeScript : MonoBehaviour
{
    public GameObject Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.Find("CatPlayer");
    }

    private void OnTriggerEnter(Collider collider)
    {
        PlayerMovement PM = Player.GetComponent<PlayerMovement>();
        PM.IsDead = true;
        StartCoroutine(PM.KillRoutine(PM.waitTime));
    }

    // private IEnumerator KillRoutine(float waitTime)
    // {
    //     yield return new WaitForSeconds(waitTime);
    //     int currentScene = SceneManager.GetActiveScene().buildIndex;
    //     SceneManager.LoadScene(currentScene);
    // }
}
