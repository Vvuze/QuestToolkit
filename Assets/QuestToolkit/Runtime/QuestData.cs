using System.Collections.Generic;
using UnityEngine;

namespace QuestToolkit
{
    /// <summary>
    /// Design-time description of a quest. Create one via
    /// Assets > Create > Quest Toolkit > Quest.
    /// </summary>
    [CreateAssetMenu(fileName = "NewQuest", menuName = "Quest Toolkit/Quest")]
    public sealed class QuestData : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField, TextArea] private string description;
        [SerializeField] private List<QuestObjective> objectives = new();

        public string Id => id;
        public string Title => title;
        public string Description => description;
        public IReadOnlyList<QuestObjective> Objectives => objectives;
    }
}
