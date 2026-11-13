using System;
using System.IO;
using UnityEngine;

    public static class SaveSystem
    {
        public static void Save()
        {
            string data = JsonUtility.ToJson(null);
            // JsonUtility.FromJson<PlayerData>();
            string savePath = Application.persistentDataPath + "save-" + DateTime.Now + ".gamesave";
            FileStream stream = new FileStream(path: savePath, FileMode.Create);
            
            
        }
    }