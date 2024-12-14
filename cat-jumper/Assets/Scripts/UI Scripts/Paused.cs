using UnityEngine;
using UnityEngine.SceneManagement;

public class Paused : MonoBehaviour
{
    public GameObject PausedState;
    public GameObject PauseMenu;
    public GameObject ControlsMenu;
    public GameObject InGameUI;
    private UI_Timer UI_Timer;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (PausedState.activeSelf)
            {
                Time.timeScale = 1;
                PausedState.SetActive(false);
                PauseMenu.SetActive(false);
                ControlsMenu.SetActive(false);
            }
            else if (!PausedState.activeSelf)
            {
                Time.timeScale = 0;
                PausedState.SetActive(true);
                PauseMenu.SetActive(true);
                ControlsMenu.SetActive(false);
            }
        }
    }
    public void ResumeGame()
    {
        Time.timeScale = 1;
        PausedState.SetActive(false);
        PauseMenu.SetActive(false);
        ControlsMenu.SetActive(false);
    }
    public void RestartLevel()
    {
        Time.timeScale = 1;
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
    public void OpenControles()
    {
        PauseMenu.SetActive(false);
        ControlsMenu.SetActive(true);
    }
    public void CloseControles()
    {
        PauseMenu.SetActive(true);
        ControlsMenu.SetActive(false);
    }
    public void QuitGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
