using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using Data;
using Saving;
using Unity.Properties;
using UnityEngine;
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
        private static List<QuestData> _activeQuests = new();
        private static List<QuestData> _completedQuests = new();

        public QuestManager()
        {
            _quests = new Quests();
            LoadCurrentQuest();
        }


        public void StartQuest(String questId)
        {
            QuestData quest = _quests.GetQuest(questId);
            if (quest != null)
            {
                DisplayQuest(quest);
            }
            else
            {
                Debug.Log("Quest not found: " + questId);
            }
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
            if (quest == null)
            {
                hasActiveQuest = false;
                return;
            }
            Debug.Log(quest.GetQuestDescription());
            hasActiveQuest = true;
            activeQuestName = quest.GetQuestTitle();
            activeQuestDescription = quest.GetQuestDescription();
            currentProgress = 0;
            maxProgress = 1;
        }


        public bool HasFinishedQuest(string questId)
        {
            return _completedQuests.Contains(_quests.GetQuest(questId));
        }

        public bool IsActiveQuest(string questId)
        {
            return _activeQuests.Contains(_quests.GetQuest(questId));
        }

        public void FinishQuest(string questId)
        {
            QuestData quest = _quests.GetQuest(questId);
            _completedQuests.Add(quest);
            _activeQuests.Remove(quest);
            Debug.Log("Next Quest: " + quest.nextQuest);
            QuestData nextQuest = _quests.GetQuest(quest.nextQuest);
            DisplayQuest(nextQuest);
            if(nextQuest != null) _activeQuests.Add(nextQuest);
        }
    }
}