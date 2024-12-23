using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LivesAndCoinsScript : MonoBehaviour
{
    public int NumCoins = 0;
    public int NumLives = 9;
    
    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("LAC");

        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);
    }
  
    public void PickupCoins()
    {
        NumCoins += 1;
        if (NumCoins >= 10)
        {
            NumCoins = 0;
            NumLives += 1;
        }
    }
    public void PickupLife()
    {
        if (NumLives < 99)
        {
            NumLives += 1;
        }
    }
}
