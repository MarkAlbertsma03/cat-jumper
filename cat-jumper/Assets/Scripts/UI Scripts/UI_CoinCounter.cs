using System.Globalization;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEditor.Rendering.LookDev;

public class UI_CoinCounter : MonoBehaviour
{
    public TextMeshProUGUI CoinCounter;
    public GameObject Count;
    private int Counter = 0;

    void Start()
    {
        Count = GameObject.Find("LivesAndCoinsDD");
    }
    void Update()
    {
        LivesAndCoinsScript LAC = Count.GetComponent<LivesAndCoinsScript>();
        Counter = LAC.NumCoins;
        CoinCounter.text = Counter.ToString("0");
    }
}
