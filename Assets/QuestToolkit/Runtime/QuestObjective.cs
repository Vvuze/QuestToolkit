using System;
using UnityEngine;

namespace QuestToolkit
{
    /// <summary>
    /// One step of a quest, for example "Collect 3 coins".
    /// Configured in the Inspector as part of a <see cref="QuestData"/> asset.
    /// </summary>
    [Serializable]
    public sealed class QuestObjective
    {
        [SerializeField] private string id;
        [SerializeField] private string description;
        [SerializeField, Min(1)] private int requiredCount = 1;

        public QuestObjective()
        {
        }

        public QuestObjective(string id, string description, int requiredCount)
        {
            this.id = id;
            this.description = description;
            this.requiredCount = requiredCount;
        }

        public string Id => id;
        public string Description => description;
        public int RequiredCount => requiredCount;
    }
}
