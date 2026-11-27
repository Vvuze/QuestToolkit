using System.Text;
using TMPro;
using UnityEngine;

namespace QuestToolkit
{
    /// <summary>
    /// Shows all quests and their objectives in a TextMeshPro label.
    /// Subscribes in OnEnable and unsubscribes in OnDisable, so it never leaks listeners.
    /// </summary>
    public sealed class QuestHud : MonoBehaviour
    {
        [SerializeField] private QuestLog questLog;
        [SerializeField] private TMP_Text label;

        private readonly StringBuilder _builder = new();

        private void OnEnable()
        {
            if (questLog == null || label == null)
            {
                Debug.LogError("QuestHud: assign QuestLog and Label in the Inspector.", this);
                return;
            }

            questLog.QuestStarted += OnQuestStarted;
            questLog.ProgressChanged += OnProgressChanged;
            questLog.QuestCompleted += OnQuestCompleted;
            Refresh();
        }

        private void OnDisable()
        {
            if (questLog == null)
                return;

            questLog.QuestStarted -= OnQuestStarted;
            questLog.ProgressChanged -= OnProgressChanged;
            questLog.QuestCompleted -= OnQuestCompleted;
        }

        private void OnQuestStarted(QuestData quest) => Refresh();

        private void OnProgressChanged(QuestData quest, string objectiveId, int current, int required) => Refresh();

        private void OnQuestCompleted(QuestData quest) => Refresh();

        private void Refresh()
        {
            _builder.Clear();

            foreach (QuestData quest in questLog.Quests)
            {
                QuestProgress progress = questLog.GetProgress(quest.Id);

                _builder.Append(quest.Title);
                if (progress.IsCompleted)
                    _builder.Append(" (done)");
                _builder.AppendLine();

                for (int i = 0; i < quest.Objectives.Count; i++)
                {
                    QuestObjective objective = quest.Objectives[i];
                    _builder.Append("  - ")
                        .Append(objective.Description)
                        .Append(": ")
                        .Append(progress.GetCount(objective.Id))
                        .Append('/')
                        .Append(objective.RequiredCount)
                        .AppendLine();
                }
            }

            label.text = _builder.ToString();
        }
    }
}
