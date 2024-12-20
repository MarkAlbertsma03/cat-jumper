using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LivesAndCoinsScript : MonoBehaviour
{
    public int NumCoins = 0;
    public int NumLives = 9;
    public TextMeshProUGUI CoinCounter;
    public TextMeshProUGUI LivesCounter;
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }
    void Start()
    {
        CoinCounter.text = NumCoins.ToString();
        LivesCounter.text = NumLives.ToString();
    }
    void PickupCoins()
    {
        NumCoins += 1;
        if (NumCoins >= 10)
        {
            NumCoins = 0;
            NumLives += 1;
        }
        CoinCounter.text = NumCoins.ToString();
        LivesCounter.text = NumLives.ToString();
    }
}
