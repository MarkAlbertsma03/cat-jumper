using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class SaveSystem
{
    public static void SaveGame(GameStorage storage)
    {
        string folderPath = Path.Combine(Application.persistentDataPath, "/Data/");
        Directory.CreateDirectory(folderPath);

        string path = Path.Combine(folderPath + "gamestorage.jmpb");

        using FileStream stream = new FileStream(path, FileMode.Create);
        BinaryFormatter formatter = new BinaryFormatter();
        GameData data = new GameData(storage);
        formatter.Serialize(stream, data);
        stream.Close();
        Debug.Log("GAME SAVED");
    }

    public static GameData LoadGame()
    {
        string path = Path.Combine(Application.persistentDataPath, "/Data/gamestorage.jmpb");
        if (File.Exists(path))
        {
            using FileStream stream = new FileStream(path, FileMode.Open);
            BinaryFormatter formatter = new BinaryFormatter();
            GameData data = formatter.Deserialize(stream) as GameData;
            stream.Close();
            Debug.Log("GAME LOADED");
            return data;
        }
        else
        {
            Debug.Log("Game save file not found in " + path + ": Creating new file...");
            return null;
        }
    }

    public static void SaveLevel(LevelStorage storage)
    {
        string folderPath = Path.Combine(Application.persistentDataPath, "/Data/");
        Directory.CreateDirectory(folderPath);

        string path = Path.Combine(folderPath + "levelstorage.jmpb");

        using FileStream stream = new FileStream(path, FileMode.Create);
        BinaryFormatter formatter = new BinaryFormatter();
        LevelData data = new LevelData(storage);
        formatter.Serialize(stream, data);
        stream.Close();
        Debug.Log("LEVEL SAVED");
    }

    public static LevelData LoadLevel()
    {
        string path = Path.Combine(Application.persistentDataPath, "/Data/levelstorage.jmpb");
        if (File.Exists(path))
        {
            using FileStream stream = new FileStream(path, FileMode.Open);
            BinaryFormatter formatter = new BinaryFormatter();
            LevelData data = formatter.Deserialize(stream) as LevelData;
            stream.Close();
            Debug.Log("LEVEL LOADED");
            return data;
        }
        else
        {
            Debug.Log("Level save file not found in " + path + ": Creating new file...");
            return null;
        }
    }

    public static void ResetSaves()
    {
        Debug.Log(Application.persistentDataPath);
        string game_path = Path.Combine(Application.persistentDataPath, "/Data/gamestorage.jmpb");
        string level_path = Path.Combine(Application.persistentDataPath, "/Data/levelstorage.jmpb");
        if (File.Exists(game_path))
        {
            File.Delete(game_path);
        }
        if (File.Exists(level_path))
        {
            File.Delete(level_path);
        }
    }
}
