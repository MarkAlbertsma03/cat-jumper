using UnityEngine;
using TMPro;

public class UI_CoinCounter : MonoBehaviour
{
    public TextMeshProUGUI CoinCounter;
    public GameObject LACDD;
    public int numCoins = 0;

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
