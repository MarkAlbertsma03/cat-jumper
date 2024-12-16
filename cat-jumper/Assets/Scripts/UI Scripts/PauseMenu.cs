using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject Pause;
    public GameObject Controls;
    public void QuitGame()
    {
        Debug.Log("QUIT");
        Application.Quit();
    }
    public void OpenControls()
    {
        Pause.SetActive(false);
        Controls.SetActive(true);
    }
    public void CloseControls()
    {
        Pause.SetActive(true);
        Controls.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !Controls.activeSelf)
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
