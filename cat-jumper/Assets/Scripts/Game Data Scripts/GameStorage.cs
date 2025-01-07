using UnityEngine;
public class GameStorage : MonoBehaviour
{
    public int levelReached = 1;
    public float totalPlayTime = 0;

    public GameObject LMDD;

    public void SaveGame()
    {
        SaveSystem.SaveGame(this);
    }

    public void LoadGame()
    {
        GameData data = SaveSystem.LoadGame();

        levelReached = data.levelReached;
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


    void Start()
    {
        LMDD = GameObject.Find("LevelManagerDD");
    }

    void Update()
    {
        totalPlayTime += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.M))
        {
            LoadGame();
            LevelManager LM = LMDD.GetComponent<LevelManager>();
            LM.levelReached = levelReached;
        }
    }
}
