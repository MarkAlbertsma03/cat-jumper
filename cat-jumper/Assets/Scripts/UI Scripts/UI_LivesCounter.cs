using UnityEngine;
using TMPro;

public class UI_LivesCounter : MonoBehaviour
{
    private Vector3 scaleChange = new Vector3(-0.1f, -0.1f, -0.1f), positionChange = new Vector3(0.0f, 0.05f, 0.0f);
    public TextMeshProUGUI LivesCounter;
    private GameObject Count;
    public int Counter = 0;
    void Start()
    {
        Count = GameObject.Find("LivesAndCoinsDD");
    }
    void Update()
    {
        LivesAndCoinsScript LAC = Count.GetComponent<LivesAndCoinsScript>();
        Counter = LAC.NumLives;
        LivesCounter.text = Counter.ToString("0");
    }
}
