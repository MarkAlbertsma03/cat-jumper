using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject Pause;
    public void QuitGame()
    {
        Debug.Log("QUIT");
        Application.Quit();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Pause.activeSelf)
            {
                Pause.SetActive(false);
            }
            else if (!Pause.activeSelf)
            {
                Pause.SetActive(true);
            }
        }
    }
}
