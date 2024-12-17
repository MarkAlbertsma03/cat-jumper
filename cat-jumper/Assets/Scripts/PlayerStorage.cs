using UnityEngine;
public class PlayerStorage : MonoBehaviour
{
    public int level = 1;
    public float totalPlayTime = 0;


    public void SavePlayer()
    {
        SaveSystem.SavePlayer(this);
    }

    public void LoadPlayer()
    {
        PlayerData data = SaveSystem.LoadPlayer();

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
            SavePlayer();
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            LoadPlayer();
        }
    }
}
