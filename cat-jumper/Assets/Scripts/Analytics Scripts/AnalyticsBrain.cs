using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;

public class AnalyticsBrain : MonoBehaviour
{
	public GameObject ADD;
    public GameObject GSDD;
    public GameObject LSDD;
    public GameObject LACDD;
    public GameObject UI2;
	
    private AnalyticsRecorder AR;
    private GameStorage GS;
    private LevelStorage LS;
    private LivesAndCoinsScript LAC;

	void Awake()
	{
		GameObject[] objs = GameObject.FindGameObjectsWithTag("Storage");
        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);
	}
	
	void Start()
    {
		UnityServices.InitializeAsync();
        AnalyticsService.Instance.StartDataCollection();

		ADD = GameObject.Find("AnalyticsDD");
        GSDD = ADD.transform.GetChild(0).gameObject;
        LSDD = ADD.transform.GetChild(1).gameObject;
        LACDD = GameObject.Find("LivesAndCoinsDD");

        AR = ADD.GetComponent<AnalyticsRecorder>();
        GS = GSDD.GetComponent<GameStorage>(); 
        LS = LSDD.GetComponent<LevelStorage>();
        LAC = LACDD.GetComponent<LivesAndCoinsScript>();
    }

	public void UpdateAnalytics(int levelCleared)
	{
		UI2 = GameObject.Find("UI2");
        UI_Timer _Timer = UI2.GetComponent<UI_Timer>();

		GS.coins = LAC.NumCoins;
        GS.lives = LAC.NumLives;
        GS.SaveGame();

        levelDataList old_lDL = LS.levelDataDictionary[levelCleared - 1];
        levelDataList lDL = old_lDL.Copy();

        if (_Timer.Timer < old_lDL.clearTime)
        {
            lDL.clearTime = _Timer.Timer;
        }
        if (old_lDL.deaths == -1)
		{
			lDL.deaths = old_lDL.deaths + LAC.Deaths + 1;
		}
		else
		{
			lDL.deaths = old_lDL.deaths + LAC.Deaths;
		}

        LS.levelDataDictionary[levelCleared - 1] = lDL;
        LS.SaveLevel();

        AR.RecordLevelComplete(levelCleared, _Timer.Timer, LAC.Deaths);

        LAC.Deaths = 0;
	}

	public void UpdateOnDeath(int level)
	{
		levelDataList old_lDL = LS.levelDataDictionary[level - 1];
        levelDataList lDL = old_lDL.Copy();

        if (old_lDL.deaths == -1)
		{
			lDL.deaths = old_lDL.deaths + LAC.Deaths + 1;
		}
		else
		{
			lDL.deaths = old_lDL.deaths + LAC.Deaths;
		}

        LS.levelDataDictionary[level - 1] = lDL;
	}

	void OnEnable()
    {
		Application.quitting += QGBlock;
	}
	void QGBlock()
    {
        AR.RecordQuitGame(GS.levelReached, GS.totalPlayTime);
    }
}

public class LevelComplete : Unity.Services.Analytics.Event
{
	public LevelComplete() : base("LevelComplete")
	{
	}

	public int userLevel { set { SetParameter("userLevel", value); } }
	public float cleartime { set { SetParameter("cleartime", value); } }
	public int deaths { set { SetParameter("deaths", value); } }
}

public class PollPosition : Unity.Services.Analytics.Event
{
	public PollPosition() : base("PollPosition")
	{
	}

	public int userLevel { set { SetParameter("userLevel", value); } }
	public float time { set { SetParameter("time", value); } }
	public string position { set { SetParameter("position", value); } }
}

public class OnDeath : Unity.Services.Analytics.Event
{
	public OnDeath() : base("OnDeath")
	{
	}

	public int userLevel { set { SetParameter("userLevel", value); } }
	public float time { set { SetParameter("time", value); } }
	public string position { set { SetParameter("position", value); } }
}

public class QuitGameEvent : Unity.Services.Analytics.Event
{
	public QuitGameEvent() : base("QuitGame")
	{
	}

	public int userLevel { set { SetParameter("userLevel", value); } }
	public float time { set { SetParameter("time", value); } }
}