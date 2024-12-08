using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;

public class AnalyticsBrain : MonoBehaviour
{


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UnityServices.InitializeAsync();
        AnalyticsService.Instance.StartDataCollection();
    }

    // Update is called once per frame
    void Update()
    {
        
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