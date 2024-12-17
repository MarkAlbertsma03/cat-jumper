using UnityEngine;
public class GameStorage : MonoBehaviour
{
    public int level = 1;
    public float totalPlayTime = 0;


    public void SaveGame()
    {
        SaveSystem.SaveGame(this);
    }

    public void LoadGame()
    {
        GameData data = SaveSystem.LoadGame();

        level = data.level;
        totalPlayTime = data.totalPlayTime;
    }

    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Storage");

        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }

        DontDestroyOnLoad(this.gameObject);
    }

    void Update()
    {
        totalPlayTime += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            level++;
        }
        if (Input.GetKeyDown(KeyCode.N))
        {
            SaveGame();
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            LoadGame();
        }
    }
}
