using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SettingsSaveManager
{
    public static void Save(string saveName, object saveData)
    {
        if (!Directory.Exists(Application.dataPath + "/settings/"))
        {
            Directory.CreateDirectory(Application.dataPath + "/settings");
        }
        string path = Application.dataPath + "/settings" + saveName + ".ini";
        string json = JsonUtility.ToJson(saveData);
        File.WriteAllText(path, saveData.ToString());
    }
    public static void Load(string path)
    {
        if (!File.Exists(path))
        {
            
        }
        else
        {
            string json = File.ReadAllText(path);
            OptionsProfile profile = JsonUtility.FromJson<OptionsProfile>(json);
        }
        //FileStream file = File.Open(path, FileMode.Open);
        //try
        //{
        //    file.Close();
        //    return file;
        //}
        //catch
        //{

        //    Debug.LogErrorFormat("Failed to load file at {0}", path);
        //    file.Close();
        //    return null;
        //}
    }
}
