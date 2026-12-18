using System.Collections.Generic;
using System.IO;
using Data;
using UnityEngine;

namespace Saving
{
    public class Quests
    {

        private List<QuestData> _quests = new();
        
        public Quests()
        {
            LoadQuests();
        }

        private void LoadQuests()
        {
            Debug.Log("Loading Quests...");
            var questFiles = Resources.LoadAll<TextAsset>("Quests");
            foreach(var questFile in questFiles)
            {
                Debug.Log("Loading Quest: " + questFile);
                Debug.Log("Text is: " +  questFile.text);
                var data = QuestData.Load(questFile.text);
                Debug.Log("Id: " + data.GetId());
                _quests.Add(data);
            }
            Debug.Log("Done Loading Quests!");
        }

        public QuestData GetQuest(string questId)
        {
            return _quests.Find((quest) => quest.GetId() == questId);
        }
    }
}