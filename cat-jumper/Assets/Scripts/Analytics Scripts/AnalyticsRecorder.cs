using UnityEngine;
using Unity.Services.Analytics;

public class AnalyticsRecorder : MonoBehaviour
{
    public GameObject player;
    private float poll_time;
    private float poll_interval = 10f;

    void Start()
    {
        poll_time = Time.time;
    }

    void Update()
    {
        if (Time.time - poll_time >= poll_interval)
        {
            float CT = Time.timeSinceLevelLoad;
            PollPosition PP = new PollPosition
            {
                userLevel = 2,
                time = CT,
                position = player.transform.position.ToString()
            };
            poll_time = Time.time;
            Debug.Log("POLLED");
            Debug.Log(CT);
        }


        if (Input.GetKeyDown(KeyCode.Y))
        {
            float CT = Time.timeSinceLevelLoad;
            LevelComplete LC = new LevelComplete
            {
                userLevel = 1,
                cleartime = CT,
                deaths = 0
            };
            AnalyticsService.Instance.RecordEvent(LC);
            Debug.Log(CT);
        }
    }
}
