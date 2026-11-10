using Data;
using Saving;
using Unity.Properties;
using UnityEngine.UIElements;

namespace Management
{
    public class QuestManager
    {
        [UxmlAttribute, CreateProperty]
        private bool hasActiveQuest = false;
        [UxmlAttribute, CreateProperty]
        private string activeQuestName = "";
        [UxmlAttribute, CreateProperty]
        private string activeQuestDescription = "";
        [UxmlAttribute, CreateProperty] 
        private int currentProgress = 0;
        [UxmlAttribute, CreateProperty] 
        private int maxProgress = 1;
        
        private static Quests _quests;

        public QuestManager()
        {
            _quests = new Quests();
            LoadCurrentQuest();
        }
        
        private void LoadCurrentQuest()
        {
            // TODO Do we have an objective?
            activeQuestName = "Test";
            activeQuestDescription = "Hi I'm very long text, you might know me as some text, this should make two lines now";
            currentProgress = 0;
            maxProgress = 1;
        }

        private void DisplayQuest(QuestData quest)
        {
            hasActiveQuest = true;
            activeQuestName = quest.QuestTitle;
            activeQuestDescription = quest.QuestDescription;
            currentProgress = 0;
            maxProgress = 1;
        }
        
        
        
    }
}