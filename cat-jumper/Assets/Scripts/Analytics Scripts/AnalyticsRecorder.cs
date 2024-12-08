using UnityEngine;
using Unity.Services.Analytics;

public class AnalyticsRecorder : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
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
