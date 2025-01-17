using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int levelReached = 1;
    public GameObject ADD;
    public GameObject GSDD;
    public GameObject LSDD;
    public GameObject LACDD;
    public GameObject UI2;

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
    }


    public bool LevelUnlocked(int level)
    {
        return level <= levelReached;
    }

    public void UpdateLevels(int levelCleared)
    {
        GameStorage GS = GSDD.GetComponent<GameStorage>();
        LevelStorage LS = LSDD.GetComponent<LevelStorage>();
        LivesAndCoinsScript LAC = LACDD.GetComponent<LivesAndCoinsScript>();

        UI2 = GameObject.Find("UI2");
        UI_Timer _Timer = UI2.GetComponent<UI_Timer>();

        if (levelCleared == levelReached)
        {
            levelReached++;
            GS.levelReached = levelReached;
        }

        levelDataList lDL = new levelDataList();
        lDL.coins = LAC.TotalCoins;
        lDL.clearTime = _Timer.Timer;

        LS.levelDataDictionary[levelReached] = lDL;

        GS.SaveGame();
        LS.SaveLevel();

        AnalyticsRecorder AR = ADD.GetComponent<AnalyticsRecorder>();
        AR.RecordLevelComplete(levelCleared, _Timer.Timer, LAC.Deaths);
    }
}
