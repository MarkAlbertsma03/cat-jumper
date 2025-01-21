using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LivesAndCoinsScript : MonoBehaviour
{
    public int NumCoins = 0;
    public int NumLives = 9;
    //public int TotalCoins = 0;
    //public int Deaths = 0;
    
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
        //TotalCoins += 1;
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
    public void LoseLife()
    {
        if (NumLives > 0)
        {
            NumLives -= 1;
            //Deaths += 1;
        }
    }

    public void OnEnable()
    {
        Debug.Log("OnEnable called");
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        //NumCoins = 0;
    }
}
