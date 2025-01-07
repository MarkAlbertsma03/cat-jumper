using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int levelReached = 1;
    public GameObject GSDD;

    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("LM");

        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);
    }

    
    void Start()
    {
        GSDD = GameObject.Find("GameStorageDD");
    }


    public bool LevelUnlocked(int level)
    {
        return level <= levelReached;
    }

    public void UpdateLevels(int levelCleared)
    {
        GameStorage GS = GSDD.GetComponent<GameStorage>();
        if (levelCleared == levelReached)
        {
            levelReached++;
            GS.levelReached = levelReached;
        }
        GS.SaveGame();
    }
}
