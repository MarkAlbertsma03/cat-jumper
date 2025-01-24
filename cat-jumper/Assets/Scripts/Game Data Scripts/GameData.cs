using UnityEngine;

[System.Serializable]
public class GameData
{
   public int levelReached;
   public float totalPlayTime;
   public int coins;
   public int lives;

   public GameData (GameStorage storage)
   {
        levelReached = storage.levelReached;
        totalPlayTime = storage.totalPlayTime;
        coins = storage.coins;
        lives = storage.lives;
   }
}
