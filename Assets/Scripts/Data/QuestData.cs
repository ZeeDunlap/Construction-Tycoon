using System;
using Unity.VisualScripting;

namespace Data
{
    [Serializable]
    public class QuestData
    {
        [Serialize] public readonly string Id;
        [Serialize] public readonly string QuestDescription;
        [Serialize] public readonly string QuestTitle;
        [Serialize] public readonly string NextQuest;

        public QuestData(string id, string title, string description, string nextQuest)
        {
            Id = id;
            QuestTitle = title;
            QuestDescription = description;
            NextQuest = nextQuest;
        }

        public string GetQuestShortText()
        {
            return QuestDescription;
        }

        public string GetQuestTitle()
        {
            return QuestTitle;
        }
    }
}