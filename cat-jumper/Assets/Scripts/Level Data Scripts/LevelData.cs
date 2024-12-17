using UnityEngine;

[System.Serializable]
public class LevelData
{
    public int coins;
    public float clearTime;

    public LevelData (LevelStorage storage)
    {
        coins = storage.coins;
        clearTime = storage.clearTime;
    }
}
