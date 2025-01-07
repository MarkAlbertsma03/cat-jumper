using UnityEngine;

[System.Serializable]
public class GameData
{
   public int levelReached;
   public float totalPlayTime;

   public GameData (GameStorage storage)
   {
        levelReached = storage.levelReached;
        totalPlayTime = storage.totalPlayTime;
   }
}
