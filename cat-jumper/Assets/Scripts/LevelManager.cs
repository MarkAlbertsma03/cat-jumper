using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int levelReached = 1;
    public GameObject GSDD;
    public GameObject LSDD;
    public GameObject LACDD;
    public GameObject Timer;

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
        GSDD = GameObject.Find("GameStorageDD");
        LSDD = GameObject.Find("LevelStorageDD");
        LACDD = GameObject.Find("LivesAndCoinsDD");
        Timer = GameObject.Find("Timer (TMP)");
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
        UI_Timer _Timer = Timer.GetComponent<UI_Timer>();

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
    }
}
