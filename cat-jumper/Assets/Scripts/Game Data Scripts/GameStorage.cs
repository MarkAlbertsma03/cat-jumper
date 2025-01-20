using UnityEngine;
public class GameStorage : MonoBehaviour
{
    public int levelReached = 1;
    public float totalPlayTime = 0;

    public GameObject LMDD;

    void Start()
    {
        LMDD = GameObject.Find("LevelManagerDD");
        LoadGame();
        LevelManager LM = LMDD.GetComponent<LevelManager>();
        LM.levelReached = levelReached;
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
        }
    }
}
