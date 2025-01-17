using System.Collections.Generic;
using UnityEngine;
public class LevelStorage : MonoBehaviour
{
    public Dictionary<int, levelDataList> levelDataDictionary = new Dictionary<int, levelDataList>();

    public void SaveLevel()
    {
        SaveSystem.SaveLevel(this);
    }

    public void LoadLevel()
    {
        LevelData data = SaveSystem.LoadLevel();
        
        levelDataDictionary = data.levelDataDictionary;
    }
}