using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public float Timer = 0f;
    // references the text of UI_timer.

    // Update is called once per frame
    void Update()
    {
        Timer += Time.deltaTime;
        // Changes timers text to "Time: current time".
        timerText.text = "Time: " + Timer.ToString("0");
    }
}
