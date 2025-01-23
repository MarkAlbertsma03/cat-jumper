using System.Collections.Generic;
using UnityEngine;
public class LevelStorage : MonoBehaviour
{
    public Dictionary<int, levelDataList> levelDataDictionary = new Dictionary<int, levelDataList>();
    
    public GameObject LMDD;

    void Awake()
    {
        LMDD = GameObject.Find("LevelManagerDD");
        LevelManager LM = LMDD.GetComponent<LevelManager>();
        if (!LM.levelEverEntered)
        {
            LoadLevel();
        }
    }

    public void SaveLevel()
    {
        SaveSystem.SaveLevel(this);
    }

    public void LoadLevel()
    {
        LevelData data = SaveSystem.LoadLevel();
        if (data != null)
        {
            levelDataDictionary = data.levelDataDictionary;
        }
        else
        {
            levelDataList default_lDL = new levelDataList();
            default_lDL.coins = 0;
            default_lDL.clearTime = int.MaxValue;
        
            for (int i = 0; i < 12; i++)
            {
                levelDataDictionary.Add(i, default_lDL);
            }
        }
    }
}