using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LivesAndCoinsScript : MonoBehaviour
{
    public int NumCoins = 0;
    public int NumLives = 9;
	
    private AudioSource coinSound;
    private AudioSource heartSound;
	
    public int Deaths = 0;
    public bool gameOver = false;
    public GameObject LMDD;

    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("LAC");

        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        AudioSource[] sounds = GetComponents<AudioSource>();
        coinSound = sounds[0];
        heartSound = sounds[1];
        LMDD = GameObject.Find("LevelManagerDD");
    }
	
    public void PickupCoins()
    {
        NumCoins += 1;
        coinSound.Play();
        if (NumCoins >= 10)
        {
            NumCoins = 0;
            NumLives += 1;
            heartSound.Play();
        }
    }
   
    public void PickupLife()
    {
        if (NumLives < 99)
        {
            NumLives += 1;
            heartSound.Play();
        }
    }

    public void LoseLife()
    {
        if (NumLives > 0)
        {
            NumLives -= 1;
            Deaths += 1;

            LevelManager LM = LMDD.GetComponent<LevelManager>();
            LM.ThroughUpdateOnDeath(SceneManager.GetActiveScene().buildIndex);
        }

        if (NumLives == 0)
        {
            LevelManager LM = LMDD.GetComponent<LevelManager>();
            if (LM.levelReached > 1)
            {
                LM.levelReached -= 1;
            }

            NumLives = 9;
            LM.GameOver();

            gameOver = true;
        }
    }
}
