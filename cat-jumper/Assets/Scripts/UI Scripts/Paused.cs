using UnityEngine;
using UnityEngine.SceneManagement;

public class Paused : MonoBehaviour
{
    public GameObject PausedState;
    public GameObject PauseMenu;
    public GameObject ControlsMenu;
    public GameObject InGameUI;
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false; 
    }
    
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
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false; 
            }
            else if (!PausedState.activeSelf)
            {
                Time.timeScale = 0;
                PausedState.SetActive(true);
                PauseMenu.SetActive(true);
                ControlsMenu.SetActive(false);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true; 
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
    public void OpenControls()
    {
        PauseMenu.SetActive(false);
        ControlsMenu.SetActive(true);
    }
    public void CloseControls()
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
