using UnityEngine;

[System.Serializable]
public class GameData
{
   public int level;
   public float totalPlayTime;

   public GameData (GameStorage storage)
   {
        level = storage.level;
        totalPlayTime = storage.totalPlayTime;
   }
}
