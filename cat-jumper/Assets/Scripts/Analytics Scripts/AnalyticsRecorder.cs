using UnityEngine;
using Unity.Services.Analytics;
using UnityEngine.Analytics;

public class AnalyticsRecorder : MonoBehaviour
{
    private float poll_time;
    private float poll_interval = 5f;

    void Start()
    {
        poll_time = Time.time;
    }

    void Update()
    {
        // if (Time.time - poll_time >= poll_interval)
        // {
        //     float CT = Time.timeSinceLevelLoad;
        //     PollPosition PP = new PollPosition
        //     {
        //         userLevel = 2,
        //         time = CT,
        //         position = player.transform.position.ToString()
        //     };
        //     poll_time = Time.time;
        //     Debug.Log("POLLED");
        //     Debug.Log(CT);
        // }
    }

    public void RecordLevelComplete(int level, float cleartime, int deaths)
    {
        LevelComplete LC = new LevelComplete
        {
            userLevel = level,
            cleartime = cleartime,
            deaths = deaths
        };
        AnalyticsService.Instance.RecordEvent(LC);
    }

    public void RecordQuitGame(int levelReached, float totalPlayTime)
    {
        QuitGame QG = new QuitGame
        {
            userLevel = levelReached,
            time = totalPlayTime
        };
        AnalyticsService.Instance.RecordEvent(QG);
    }
}
