using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject Main;
    public GameObject Options;
    public GameObject Controls;
    public GameObject Statistics;
    public GameObject Levels;


    void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OpenOptions()
    {
        Main.SetActive(false);
        Options.SetActive(true);
        Controls.SetActive(false);
        Statistics.SetActive(false);
        Levels.SetActive(false);
    }
    public void CloseOptions()
    {
        Main.SetActive(true);
        Options.SetActive(false);
        Controls.SetActive(false);
        Statistics.SetActive(false);
        Levels.SetActive(false);
    }
    public void OpenControls()
    {
        Main.SetActive(false);
        Options.SetActive(false);
        Controls.SetActive(true);
        Statistics.SetActive(false);
        Levels.SetActive(false);
    }
    public void CloseControls()
    {
        Main.SetActive(false);
        Options.SetActive(true);
        Controls.SetActive(false);
        Statistics.SetActive(false);
        Levels.SetActive(false);
    }
    public void OpenHighscores()
    {
        Main.SetActive(false);
        Options.SetActive(false);
        Controls.SetActive(false);
        Statistics.SetActive(true);
        Levels.SetActive(false);
    }
    public void CloseHighscores()
    {
        Main.SetActive(false);
        Options.SetActive(true);
        Controls.SetActive(false);
        Statistics.SetActive(false);
        Levels.SetActive(false);

        Statistics.transform.GetChild(0).gameObject.SetActive(true);
        Statistics.transform.GetChild(1).gameObject.SetActive(false);
        Statistics.transform.GetChild(2).gameObject.SetActive(false);
    }
    public void OpenLevels()
    {
        Main.SetActive(false);
        Options.SetActive(false);
        Controls.SetActive(false);
        Statistics.SetActive(false);
        Levels.SetActive(true);
    }
    public void CloseLevels()
    {
        Main.SetActive(true);
        Options.SetActive(false);
        Controls.SetActive(false);
        Statistics.SetActive(false);
        Levels.SetActive(false);
    }
    public void QuitGame()
    {
        Debug.Log("QUIT");
        Application.Quit();
    }
}
