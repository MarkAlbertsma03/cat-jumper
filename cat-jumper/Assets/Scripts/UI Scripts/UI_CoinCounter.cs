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
    public GameObject LACDD;
    private int numCoins = 0;

    void Start()
    {
        LACDD = GameObject.Find("LivesAndCoinsDD");
    }

    void Update()
    {
        LivesAndCoinsScript LAC = LACDD.GetComponent<LivesAndCoinsScript>();
        numCoins = LAC.NumCoins;
        CoinCounter.text = numCoins.ToString("0");
    }
}
