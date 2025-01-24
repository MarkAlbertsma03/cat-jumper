using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public int levelReached = 1;

    public bool levelEverEntered = false;
    public GameObject MM;

    public GameObject ADD;
    public AnalyticsBrain AB;

    public GameObject GSDD;
    public GameStorage GS;

    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("LM");

        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        ADD = GameObject.Find("AnalyticsDD");
        AB = ADD.GetComponent<AnalyticsBrain>();
        GSDD = ADD.transform.GetChild(0).gameObject;
        GS = GSDD.GetComponent<GameStorage>();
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
            GS.levelReached = levelReached;
        }

        AB.UpdateAnalytics(levelCleared);
    }

    public void ThroughUpdateOnDeath(int level)
    {
        AB.UpdateOnDeath(level);
    }

    public void GameOver()
    {
        GS.levelReached = levelReached;
        GS.lives = 9;
        GS.SaveGame();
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
