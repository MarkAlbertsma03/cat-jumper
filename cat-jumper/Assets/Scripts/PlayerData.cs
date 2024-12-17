using UnityEngine;

[System.Serializable]
public class PlayerData
{
   public int level;
   public float totalPlayTime;

   public PlayerData (PlayerStorage player)
   {
        level = player.level;
        totalPlayTime = player.totalPlayTime;
   }
}
