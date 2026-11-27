using System.Collections.Generic;
using UnityEngine;

namespace QuestToolkit
{
    /// <summary>Starts the listed quests when the scene begins.</summary>
    public sealed class QuestStarter : MonoBehaviour
    {
        [SerializeField] private QuestLog questLog;
        [SerializeField] private List<QuestData> quests = new();

        private void Start()
        {
            if (questLog == null)
            {
                Debug.LogError("QuestStarter: assign a QuestLog in the Inspector.", this);
                return;
            }

            for (int i = 0; i < quests.Count; i++)
                questLog.StartQuest(quests[i]);
        }
    }
}
