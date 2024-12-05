using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject Pause;
    public GameObject Controles;
    public void QuitGame()
    {
        Debug.Log("QUIT");
        Application.Quit();
    }
    public void OpenControles()
    {
        Pause.SetActive(false);
        Controles.SetActive(true);
    }
    public void CloseControles()
    {
        Pause.SetActive(true);
        Controles.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !Controles.activeSelf)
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
