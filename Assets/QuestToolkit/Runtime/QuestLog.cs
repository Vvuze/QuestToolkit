using System;
using System.Collections.Generic;
using UnityEngine;

namespace QuestToolkit
{
    /// <summary>
    /// Scene-level entry point: starts quests and routes progress reports to them.
    /// Other scripts (UI, audio, triggers) subscribe to its events instead of
    /// holding references to individual quests.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class QuestLog : MonoBehaviour
    {
        private sealed class Entry
        {
            public Entry(QuestData data, QuestProgress progress)
            {
                Data = data;
                Progress = progress;
            }

            public QuestData Data { get; }
            public QuestProgress Progress { get; }
            public Action<string, int, int> OnChanged;
            public Action OnCompleted;
        }

        private readonly Dictionary<string, Entry> _entries = new();
        private readonly List<Entry> _buffer = new();

        public event Action<QuestData> QuestStarted;

        /// <summary>Arguments: quest, objective id, current count, required count.</summary>
        public event Action<QuestData, string, int, int> ProgressChanged;

        public event Action<QuestData> QuestCompleted;

        public IEnumerable<QuestData> Quests
        {
            get
            {
                foreach (Entry entry in _entries.Values)
                    yield return entry.Data;
            }
        }

        public bool StartQuest(QuestData data)
        {
            if (data == null)
            {
                Debug.LogWarning("QuestLog: quest data is missing.", this);
                return false;
            }

            if (!string.IsNullOrEmpty(data.Id) && _entries.ContainsKey(data.Id))
                return false;

            QuestProgress progress;
            try
            {
                progress = new QuestProgress(data.Id, data.Objectives);
            }
            catch (ArgumentException exception)
            {
                Debug.LogError($"QuestLog: quest '{data.name}' is invalid. {exception.Message}", data);
                return false;
            }

            Entry entry = new(data, progress);
            entry.OnChanged = (objectiveId, current, required) =>
                ProgressChanged?.Invoke(data, objectiveId, current, required);
            entry.OnCompleted = () => QuestCompleted?.Invoke(data);

            progress.ObjectiveChanged += entry.OnChanged;
            progress.Completed += entry.OnCompleted;

            _entries.Add(data.Id, entry);
            QuestStarted?.Invoke(data);
            return true;
        }

        /// <summary>Reports progress to every active quest that has this objective.</summary>
        public void ReportProgress(string objectiveId, int amount = 1)
        {
            // Copy first: listeners may start new quests while we iterate.
            _buffer.Clear();
            _buffer.AddRange(_entries.Values);

            for (int i = 0; i < _buffer.Count; i++)
                _buffer[i].Progress.Report(objectiveId, amount);

            _buffer.Clear();
        }

        public QuestProgress GetProgress(string questId)
        {
            return _entries.TryGetValue(questId, out Entry entry) ? entry.Progress : null;
        }

        private void OnDestroy()
        {
            foreach (Entry entry in _entries.Values)
            {
                entry.Progress.ObjectiveChanged -= entry.OnChanged;
                entry.Progress.Completed -= entry.OnCompleted;
            }

            _entries.Clear();
        }
    }
}
