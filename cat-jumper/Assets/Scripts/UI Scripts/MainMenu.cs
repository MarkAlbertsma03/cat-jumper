using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject Main;
    public GameObject Options;
    public GameObject Controls;
    public GameObject Levels;
    void Start()
    {
        SceneManager.LoadScene("UI", LoadSceneMode.Additive);
    }
    public void OpenOptions()
    {
        Main.SetActive(false);
        Options.SetActive(true);
        Controls.SetActive(false);
        Levels.SetActive(false);
    }
    public void CloseOptions()
    {
        Main.SetActive(true);
        Options.SetActive(false);
        Controls.SetActive(false);
        Levels.SetActive(false);
    }
    public void OpenControls()
    {
        Main.SetActive(false);
        Options.SetActive(false);
        Controls.SetActive(true);
        Levels.SetActive(false);
    }
    public void CloseControls()
    {
        Main.SetActive(false);
        Options.SetActive(true);
        Controls.SetActive(false);
        Levels.SetActive(false);
    }
    public void OpenLevels()
    {
        Main.SetActive(false);
        Options.SetActive(false);
        Controls.SetActive(false);
        Levels.SetActive(true);
    }
    public void CloseLevels()
    {
        Main.SetActive(true);
        Options.SetActive(false);
        Controls.SetActive(false);
        Levels.SetActive(false);
    }
    public void QuitGame()
    {
        Debug.Log("QUIT");
        Application.Quit();
    }
}
