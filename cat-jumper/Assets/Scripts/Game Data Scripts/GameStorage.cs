using UnityEngine;
public class GameStorage : MonoBehaviour
{
    public int levelReached = 1;
    public float totalPlayTime = 0;
    public int coins = 0;
    public int lives = 9;

    public GameObject LMDD;
    public GameObject LACDD;

    void Awake()
    {
        LMDD = GameObject.Find("LevelManagerDD");
        LACDD = GameObject.Find("LivesAndCoinsDD");
        LevelManager LM = LMDD.GetComponent<LevelManager>();
        LivesAndCoinsScript LAC = LACDD.GetComponent<LivesAndCoinsScript>();

        if (!LM.levelEverEntered)
        {
            LoadGame();
            LM.levelReached = levelReached;
            LAC.NumCoins = coins;
            LAC.NumLives = lives;
        }

    }

    void Update()
    {
        totalPlayTime += Time.deltaTime;
    }

    public void SaveGame()
    {
        SaveSystem.SaveGame(this);
    }
    
    public void LoadGame()
    {
        GameData data = SaveSystem.LoadGame();
        if (data != null)
        {
            levelReached = data.levelReached;
            totalPlayTime = data.totalPlayTime;
            coins = data.coins;
            lives = data.lives;
        }
    }
}
