using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public int levelReached = 1;
    // public GameObject ADD;
    // public GameObject GSDD;
    // public GameObject LSDD;
    // public GameObject LACDD;

    // public AnalyticsRecorder AR;
    // public GameStorage GS;
    // public LevelStorage LS;
    // public LivesAndCoinsScript LAC;

    // public GameObject UI2;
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

    void Start()
    {
        // ADD = GameObject.Find("AnalyticsDD");
        // GSDD = ADD.transform.GetChild(0).gameObject;
        // LSDD = ADD.transform.GetChild(1).gameObject;
        // LACDD = GameObject.Find("LivesAndCoinsDD");

        // AR = ADD.GetComponent<AnalyticsRecorder>();
        // GS = GSDD.GetComponent<GameStorage>(); 
        // LS = LSDD.GetComponent<LevelStorage>();
        // LAC = LACDD.GetComponent<LivesAndCoinsScript>();
    }


    public bool LevelUnlocked(int level)
    {
        return level <= levelReached;
    }

    public void UpdateLevels(int levelCleared)
    {
        // UI2 = GameObject.Find("UI2");
        // UI_Timer _Timer = UI2.GetComponent<UI_Timer>();

        // if (levelCleared == levelReached)
        // {
        //     levelReached++;
        //     GS.levelReached = levelReached;
        // }

        // levelDataList old_lDL = LS.levelDataDictionary[levelCleared];
        // levelDataList lDL = old_lDL.Copy();

        // if (LAC.TotalCoins > old_lDL.coins)
        // {
        //     lDL.coins = old_lDL.coins;
        // }
        // if (_Timer.Timer < old_lDL.clearTime)
        // {
        //     lDL.clearTime = old_lDL.clearTime;
        // }

        // LS.levelDataDictionary[levelCleared] = lDL;
        // Debug.Log(LS.levelDataDictionary);

        // GS.SaveGame();
        // LS.SaveLevel();

        //AR.RecordLevelComplete(levelCleared, _Timer.Timer, LAC.Deaths);
    }


    void OnEnable()
	{
		Application.quitting += QGBlock;
	}
    void QGBlock()
    {
        // AR.RecordQuitGame(levelReached, GS.totalPlayTime);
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
