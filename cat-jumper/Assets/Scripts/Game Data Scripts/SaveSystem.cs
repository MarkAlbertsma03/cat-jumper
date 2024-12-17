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
        Debug.Log("SAVED");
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
            Debug.Log("LOADED");
            return data;
        }
        else
        {
            Debug.LogError("Save file not found in " + path);
            return null;
        }
    }
}
