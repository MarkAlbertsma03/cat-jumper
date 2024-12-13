using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject Main;
    public GameObject Options;
    public GameObject Controles;
    public GameObject Levels;
    public void OpenOptions()
    {
        Main.SetActive(false);
        Options.SetActive(true);
        Controles.SetActive(false);
        Levels.SetActive(false);
    }
    public void CloseOptions()
    {
        Main.SetActive(true);
        Options.SetActive(false);
        Controles.SetActive(false);
        Levels.SetActive(false);
    }
    public void OpenControles()
    {
        Main.SetActive(false);
        Options.SetActive(false);
        Controles.SetActive(true);
        Levels.SetActive(false);
    }
    public void CloseControles()
    {
        Main.SetActive(false);
        Options.SetActive(true);
        Controles.SetActive(false);
        Levels.SetActive(false);
    }
    public void OpenLevels()
    {
        Main.SetActive(false);
        Options.SetActive(false);
        Controles.SetActive(false);
        Levels.SetActive(true);
    }
    public void CloseLevels()
    {
        Main.SetActive(true);
        Options.SetActive(false);
        Controles.SetActive(false);
        Levels.SetActive(false);
    }
    public void QuitGame()
    {
        Debug.Log("QUIT");
        Application.Quit();
    }
}
