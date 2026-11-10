using System.Collections.Generic;
using System.IO;
using Data;
using UnityEngine;

namespace Saving
{
    public class Quests
    {
        private readonly string _questsDataPath = Path.Combine(Application.streamingAssetsPath, "Quests");
        private List<QuestData> _quests = new();
        
        public Quests()
        {
            LoadQuests();
        }

        private void LoadQuests()
        {
            Debug.Log("Loading Quests...");
            var questFiles = Directory.GetFiles(_questsDataPath, "*.json");
            foreach(var questFile in questFiles)
            {
                Debug.Log("Loading Quest: " + questFile);
                _quests.Add(JsonUtility.FromJson<QuestData>(File.ReadAllText(questFile)));
            }
            Debug.Log("Done Loading Quests!");
        }

        public QuestData GetQuest(string questId)
        {
            return _quests.Find((quest) => quest.Id == questId);
        }
    }
}