using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public int levelReached = 1;
    public bool levelEverEntered = false;

    public GameObject MM;

    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("LM");

        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);
    }

    public bool LevelUnlocked(int level)
    {
        return level <= levelReached;
    }

    public void UpdateLevels(int levelCleared)
    {
        if (levelCleared == levelReached)
        {
            levelReached++;
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoad;
    }

    void OnSceneLoad(Scene scene, LoadSceneMode loadSceneMode)
    {
        if (scene.buildIndex == 0 && levelEverEntered)
        {
            MM = GameObject.Find("MainMenu");
            MainMenu mainMenu = MM.GetComponent<MainMenu>();
            mainMenu.OpenLevels();  
        }
    }
}
