using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public int levelReached = 1;
    
    public GameObject ADD;
    public GameObject GSDD;
    public GameObject LSDD;
    public GameObject LACDD;
    public GameObject UI2;
	
    private AnalyticsRecorder AR;
    private GameStorage GS;
    private LevelStorage LS;
    private LivesAndCoinsScript LAC;
	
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
        ADD = GameObject.Find("AnalyticsDD");
        GSDD = ADD.transform.GetChild(0).gameObject;
        LSDD = ADD.transform.GetChild(1).gameObject;
        LACDD = GameObject.Find("LivesAndCoinsDD");

        AR = ADD.GetComponent<AnalyticsRecorder>();
        GS = GSDD.GetComponent<GameStorage>(); 
        LS = LSDD.GetComponent<LevelStorage>();
        LAC = LACDD.GetComponent<LivesAndCoinsScript>();
    }


    public bool LevelUnlocked(int level)
    {
        return level <= levelReached;
    }

    public void UpdateLevels(int levelCleared)
    {
        UI2 = GameObject.Find("UI2");
        UI_Timer _Timer = UI2.GetComponent<UI_Timer>();

        if (levelCleared == levelReached)
        {
            levelReached++;
            GS.levelReached = levelReached;
        }

        GS.coins = LAC.NumCoins;
        GS.lives = LAC.NumLives;
        GS.SaveGame();

        levelDataList old_lDL = LS.levelDataDictionary[levelCleared - 1];
        levelDataList lDL = old_lDL.Copy();

        if (_Timer.Timer < old_lDL.clearTime)
        {
            lDL.clearTime = _Timer.Timer;
        }
        if (LAC.TotalCoins > old_lDL.coins)
        {
            lDL.coins = LAC.TotalCoins;
        }
        if (LAC.Deaths < old_lDL.deaths)
        {
            lDL.deaths = LAC.Deaths;
        }

        LS.levelDataDictionary[levelCleared - 1] = lDL;
        LS.SaveLevel();

        AR.RecordLevelComplete(levelCleared, _Timer.Timer, LAC.Deaths);

        LAC.TotalCoins = 0;
        LAC.Deaths = 0;
    }


    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoad;
        Application.quitting += QGBlock;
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

    void QGBlock()
    {
        AR.RecordQuitGame(levelReached, GS.totalPlayTime);
    }
}
