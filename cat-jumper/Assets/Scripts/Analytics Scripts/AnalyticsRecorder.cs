using UnityEngine;
using Unity.Services.Analytics;
using UnityEngine.Analytics;
using System;
using UnityEngine.SceneManagement;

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
        if (Input.GetKeyDown(KeyCode.L) && SceneManager.GetActiveScene().buildIndex == 0)
        {
            Debug.Log("RESET");
            SaveSystem.ResetSaves();
            SceneManager.LoadScene(0);
        }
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
        QuitGameEvent QG = new QuitGameEvent
        {
            userLevel = levelReached,
            time = totalPlayTime
        };
        AnalyticsService.Instance.RecordEvent(QG);
    }
}
