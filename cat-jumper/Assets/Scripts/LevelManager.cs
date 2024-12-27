using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int levelReached = 1;

    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("LM");

        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);
    }

    public bool LevelUnlocked(int level)
    {
        return level <= levelReached;
    }

    public void UpdateLevels(int levelCleared)
    {
        if (levelCleared == levelReached)
        {
            levelReached++;
        }
    }
}
