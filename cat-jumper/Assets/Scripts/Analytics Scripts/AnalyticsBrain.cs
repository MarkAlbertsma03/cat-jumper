using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;

public class AnalyticsBrain : MonoBehaviour
{
    void Start()
    {
        UnityServices.InitializeAsync();
        AnalyticsService.Instance.StartDataCollection();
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