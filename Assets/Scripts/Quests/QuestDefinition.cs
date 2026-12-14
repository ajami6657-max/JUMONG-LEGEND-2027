using System;
using UnityEngine;

namespace JumongLegend.Quests
{
    [CreateAssetMenu(menuName = "Jumong Legend/Quest Definition", fileName = "Quest_")]
    public sealed class QuestDefinition : ScriptableObject
    {
        public string questId;
        public string titleFa;
        [TextArea(2, 5)] public string descriptionFa;
        public int requiredProgress = 1;
        public bool isMainQuest;
    }

    public sealed class QuestTracker : MonoBehaviour
    {
        public event Action<QuestDefinition, int, int> ProgressChanged;
        public event Action<QuestDefinition> QuestCompleted;

        private QuestDefinition activeQuest;
        private int progress;

        public void Begin(QuestDefinition quest)
        {
            if (quest == null)
                return;

            activeQuest = quest;
            progress = 0;
            ProgressChanged?.Invoke(activeQuest, progress, Mathf.Max(1, activeQuest.requiredProgress));
        }

        public void AddProgress(int amount = 1)
        {
            if (activeQuest == null || amount <= 0)
                return;

            int target = Mathf.Max(1, activeQuest.requiredProgress);
            progress = Mathf.Min(target, progress + amount);
            ProgressChanged?.Invoke(activeQuest, progress, target);

            if (progress >= target)
            {
                QuestDefinition completed = activeQuest;
                activeQuest = null;
                QuestCompleted?.Invoke(completed);
            }
        }
    }
}
