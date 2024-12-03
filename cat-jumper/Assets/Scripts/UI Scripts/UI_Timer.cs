using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    // references the text of UI_timer.

    // Update is called once per frame
    void Update()
    {
        // Changes timers text to "Time: current time".
        timerText.text = "Time: " + Time.time.ToString("0");
    }
}
