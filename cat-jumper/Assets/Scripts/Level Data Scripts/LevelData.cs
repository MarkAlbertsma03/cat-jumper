using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[System.Serializable]
public class LevelData
{
    public Dictionary<int, levelDataList> levelDataDictionary;

    public LevelData (LevelStorage storage)
    {
        levelDataDictionary = storage.levelDataDictionary;
    }
}

[System.Serializable]
public class levelDataList
{
    public int coins {get;set;}
    public float clearTime {get;set;}
    public int deaths {get;set;}

    public levelDataList Copy()
    {
        levelDataList copy_lDL = new levelDataList();
        copy_lDL.coins = coins;
        copy_lDL.clearTime = clearTime;
        copy_lDL.deaths = deaths;
        return copy_lDL;
    }
}