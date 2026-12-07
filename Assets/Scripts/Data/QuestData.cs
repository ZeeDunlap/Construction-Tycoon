using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class QuestData
    {
        public string id;
        public string questDescription;
        public string questTitle;
        public string nextQuest;

        /*public QuestData(string id, string title, string description, string nextQuest)
        {
            Id = id;
            QuestTitle = title;
            QuestDescription = description;
            NextQuest = nextQuest;
        }*/

        /*public QuestData() {}*/

        public static QuestData Load(string questFile)
        {
            return JsonUtility.FromJson<QuestData>(questFile);
        }

        public string GetQuestShortText()
        {
            return questDescription;
        }

        public string GetQuestTitle()
        {
            return questTitle;
        }

        public string GetQuestDescription()
        {
            return questDescription;
        }

        public string GetId()
        {
            return id;
        }
    }
}